using System;
using System.IO;
using System.Linq;
using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.Settings;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.Services.Implementations;
using MouseLabAvaloniaDesktop.Services.Implementations.Dock;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;
using Xunit;
using ModelsPoint = MouseLabAvaloniaDesktop.Models.Point;

namespace MouseLabAvaloniaDesktop.Tests;

public class MovementSettingsTests
{
    [Fact]
    public void MovementSettingsRejectsNegativeAndNonFiniteValues()
    {
        var settings = new MovementSettings();

        Assert.False(settings.TrySetInitialSpeed(-1d));
        Assert.True(settings.HasInitialSpeedError);
        Assert.False(settings.IsValid);

        Assert.False(settings.TrySetAcceleration(double.NaN));
        Assert.True(settings.HasAccelerationError);

        Assert.False(settings.TrySetDelayMs(-1));
        Assert.True(settings.HasDelayMsError);
    }

    [Fact]
    public void MovementSettingsAppliesValidValuesAndClearsErrors()
    {
        var settings = new MovementSettings();
        Assert.False(settings.TrySetInitialSpeed(-1d));

        Assert.True(settings.TrySetInitialSpeed(12.5d));
        Assert.True(settings.TrySetAcceleration(2.25d));
        Assert.True(settings.TrySetDelayMs(30));

        Assert.Equal(12.5d, settings.InitialSpeed);
        Assert.Equal(2.25d, settings.Acceleration);
        Assert.Equal(30, settings.DelayMs);
        Assert.True(settings.IsValid);
        Assert.False(settings.HasInitialSpeedError);
    }

    [Fact]
    public void GetFinalSpeedConvertsPixelPathWithSensorPpi()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        WorktopNode source = env.WorktopModel.AddNode(10, 20, "0");
        WorktopNode target = env.WorktopModel.AddNode(110, 20, "1");
        env.WorktopModel.Connect(source.Id, target.Id);
        source.MovementSettings.TrySetInitialSpeed(3d);
        source.MovementSettings.TrySetAcceleration(2d);

        Assert.Equal(Math.Sqrt(16.52d), env.WorktopModel.GetFinalSpeed(source.Id, 50d), 12);
        Assert.Equal(Math.Sqrt(12.76d), env.WorktopModel.GetFinalSpeed(source.Id, 100d), 12);
    }

    [Fact]
    public void CurvedConnectionProducesHigherFinalSpeedThanStraight()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        WorktopNode source = env.WorktopModel.AddNode(10, 20, "0");
        WorktopNode target = env.WorktopModel.AddNode(110, 20, "1");
        env.WorktopModel.Connect(source.Id, target.Id);
        source.MovementSettings.TrySetInitialSpeed(3d);
        source.MovementSettings.TrySetAcceleration(2d);

        double straight = env.WorktopModel.GetFinalSpeed(source.Id, 50d);

        env.WorktopModel.SetConnectionKind(source.Id, ConnectionKinds.Curved);

        Assert.True(env.WorktopModel.GetFinalSpeed(source.Id, 50d) > straight);
    }

    [Fact]
    public void GetFinalSpeedWithoutOutgoingConnectionReturnsInitialSpeed()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        WorktopNode source = env.WorktopModel.AddNode(10, 20, "0");
        source.MovementSettings.TrySetInitialSpeed(3d);
        source.MovementSettings.TrySetAcceleration(2d);

        Assert.Equal(3d, env.WorktopModel.GetFinalSpeed(source.Id, 50d));
    }

    [Fact]
    public void ProjectRoundTripsNodeMovementSettings()
    {
        string path = Path.Combine(Path.GetTempPath(), $"mouselab-{Guid.NewGuid():N}.json");
        try
        {
            File.Create(path).Close();
            var env = new ModelingEnv(new MatrixRandomizer());
            var service = new ProjectService(new UiSettings(), new ModelingSettings(), env, new DockLayoutService());
            WorktopNode node = env.WorktopModel.AddNode(10, 20, "0");
            node.MovementSettings.TrySetInitialSpeed(12.5d);
            node.MovementSettings.TrySetAcceleration(2.25d);
            node.MovementSettings.TrySetDelayMs(30);
            node.MovementSettings.WheelBeforeMovement = -3;
            node.MovementSettings.IsRaised = true;

            service.SaveTo(path);

            var loadedEnv = new ModelingEnv(new MatrixRandomizer());
            var loadedService = new ProjectService(new UiSettings(), new ModelingSettings(), loadedEnv, new DockLayoutService());
            loadedService.Load(path);
            MovementSettings loaded = Assert.Single(loadedEnv.WorktopModel.Nodes).MovementSettings;

            Assert.Equal(12.5d, loaded.InitialSpeed);
            Assert.Equal(2.25d, loaded.Acceleration);
            Assert.Equal(30, loaded.DelayMs);
            Assert.Equal(-3, loaded.WheelBeforeMovement);
            Assert.True(loaded.IsRaised);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void LoadingProjectWithoutMovementSettingsUsesDefaults()
    {
        string path = Path.Combine(Path.GetTempPath(), $"mouselab-{Guid.NewGuid():N}.json");
        try
        {
            const string json = "{\"worktop\":{\"resolution\":512,\"seed\":42,\"nodes\":[{\"id\":\"11111111-1111-1111-1111-111111111111\",\"x\":10,\"y\":20,\"label\":\"0\"}],\"connections\":[]}}";
            File.WriteAllText(path, json);

            var env = new ModelingEnv(new MatrixRandomizer());
            var service = new ProjectService(new UiSettings(), new ModelingSettings(), env, new DockLayoutService());

            service.Load(path);
            MovementSettings loaded = Assert.Single(env.WorktopModel.Nodes).MovementSettings;

            Assert.Equal(10d, loaded.InitialSpeed);
            Assert.Equal(0d, loaded.Acceleration);
            Assert.Equal(0, loaded.DelayMs);
            Assert.Equal(0, loaded.WheelBeforeMovement);
            Assert.False(loaded.IsRaised);
            Assert.Empty(loaded.Actions);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void MovementPropertiesToolValidatesSavesAndResetsDrafts()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new MovementPropertiesViewModel(new FakeTranslationService(), vm);

        vm.OnCanvasPressed(new ModelsPoint(110, 110));
        WorktopNode node = Assert.Single(env.WorktopModel.Nodes);
        node.MovementSettings.TrySetInitialSpeed(4d);
        node.MovementSettings.TrySetAcceleration(1d);
        node.MovementSettings.TrySetDelayMs(7);
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(Assert.Single(vm.Nodes));

        Assert.Equal("4", tool.InitialSpeedText);
        Assert.Equal("1", tool.AccelerationText);
        Assert.Equal("7", tool.DelayText);
        Assert.Equal(4d, tool.FinalSpeed, 12);

        tool.InitialSpeedText = "20";
        Assert.True(tool.HasChanges);
        Assert.True(tool.SaveCommand.CanExecute(null));

        tool.AccelerationText = "abc";
        Assert.True(tool.HasAccelerationError);
        Assert.False(tool.HasChanges);
        Assert.False(tool.SaveCommand.CanExecute(null));

        tool.AccelerationText = "2";
        tool.DelayText = "5";
        Assert.True(tool.SaveCommand.CanExecute(null));
        tool.SaveCommand.Execute(null);

        Assert.Equal(20d, node.MovementSettings.InitialSpeed);
        Assert.Equal(2d, node.MovementSettings.Acceleration);
        Assert.Equal(5, node.MovementSettings.DelayMs);
        Assert.False(tool.HasChanges);
        Assert.Equal("20", tool.InitialSpeedText);
        Assert.Equal(20d, tool.FinalSpeed, 12);

        tool.DelayText = "99";
        Assert.True(tool.ResetCommand.CanExecute(null));
        tool.ResetCommand.Execute(null);

        Assert.Equal("5", tool.DelayText);
        Assert.False(tool.HasChanges);
    }

    [Fact]
    public void NodePropertiesToolSavesAndResetsBothSections()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new NodePropertiesViewModel(new FakeTranslationService(), vm);

        vm.OnCanvasPressed(new ModelsPoint(110, 110));
        WorktopNode node = Assert.Single(env.WorktopModel.Nodes);
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(Assert.Single(vm.Nodes));

        Assert.NotNull(tool.MovementProperties);
        Assert.Equal("10", tool.MovementProperties.InitialSpeedText);

        tool.XText = "25";
        tool.MovementProperties.InitialSpeedText = "12";
        Assert.True(tool.HasChanges);
        Assert.True(tool.SaveCommand.CanExecute(null));
        tool.SaveCommand.Execute(null);

        Assert.Equal(25, node.X);
        Assert.Equal(12d, node.MovementSettings.InitialSpeed);
        Assert.False(tool.HasChanges);

        tool.XText = "30";
        tool.MovementProperties.InitialSpeedText = "99";
        Assert.True(tool.ResetCommand.CanExecute(null));
        tool.ResetCommand.Execute(null);

        Assert.Equal("25", tool.XText);
        Assert.Equal("12", tool.MovementProperties.InitialSpeedText);
        Assert.False(tool.HasChanges);
    }

    [Fact]
    public void NodePropertiesToolBlocksSaveWhenMovementDraftInvalid()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new NodePropertiesViewModel(new FakeTranslationService(), vm);

        vm.OnCanvasPressed(new ModelsPoint(110, 110));
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(Assert.Single(vm.Nodes));

        tool.MovementProperties.InitialSpeedText = "abc";

        Assert.True(tool.HasErrors);
        Assert.False(tool.HasChanges);
        Assert.False(tool.SaveCommand.CanExecute(null));
    }

    [Fact]
    public void FinalSpeedUpdatesWhenSensorPpiChanges()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        WorktopNode source = env.WorktopModel.AddNode(10, 20, "0");
        WorktopNode target = env.WorktopModel.AddNode(110, 20, "1");
        env.WorktopModel.Connect(source.Id, target.Id);
        source.MovementSettings.TrySetInitialSpeed(3d);
        source.MovementSettings.TrySetAcceleration(2d);
        env.Mouse.TrySetNativeSensorResolutionPpi(50);

        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new MovementPropertiesViewModel(new FakeTranslationService(), vm);

        env.RaiseWorktopModelChanged();
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(vm.Nodes.ElementAt(0));

        Assert.Equal(Math.Sqrt(16.52d), tool.FinalSpeed, 12);

        bool notified = false;
        tool.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(tool.FinalSpeed))
                notified = true;
        };

        env.Mouse.TrySetNativeSensorResolutionPpi(100);

        Assert.True(notified);
        Assert.Equal(Math.Sqrt(12.76d), tool.FinalSpeed, 12);
    }

    [Fact]
    public void SensorPpiChangeKeepsMovementDrafts()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new MovementPropertiesViewModel(new FakeTranslationService(), vm);

        vm.OnCanvasPressed(new ModelsPoint(110, 110));
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(Assert.Single(vm.Nodes));

        tool.InitialSpeedText = "99";
        Assert.True(tool.HasChanges);

        env.Mouse.TrySetNativeSensorResolutionPpi(250);

        Assert.Equal("99", tool.InitialSpeedText);
        Assert.True(tool.HasChanges);
    }

    [Fact]
    public void GetEstimatedMovementTimeMsUsesPathLengthAndAcceleration()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        WorktopNode source = env.WorktopModel.AddNode(10, 20, "0");
        WorktopNode target = env.WorktopModel.AddNode(110, 20, "1");
        env.WorktopModel.Connect(source.Id, target.Id);
        source.MovementSettings.TrySetInitialSpeed(3d);
        source.MovementSettings.TrySetAcceleration(2d);

        double expected = 2d * 1.88d / (Math.Sqrt(16.52d) + 3d) * 1000d;

        Assert.Equal(expected, env.WorktopModel.GetEstimatedMovementTimeMs(source.Id, 50d), 6);
    }

    [Fact]
    public void GetEstimatedMovementTimeMsHandlesZeroAcceleration()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        WorktopNode source = env.WorktopModel.AddNode(10, 20, "0");
        WorktopNode target = env.WorktopModel.AddNode(110, 20, "1");
        env.WorktopModel.Connect(source.Id, target.Id);
        source.MovementSettings.TrySetInitialSpeed(10d);

        Assert.Equal(188d, env.WorktopModel.GetEstimatedMovementTimeMs(source.Id, 50d), 6);
    }

    [Fact]
    public void EstimatedMovementTimeUpdatesWhenSensorPpiChanges()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        WorktopNode source = env.WorktopModel.AddNode(10, 20, "0");
        WorktopNode target = env.WorktopModel.AddNode(110, 20, "1");
        env.WorktopModel.Connect(source.Id, target.Id);
        source.MovementSettings.TrySetInitialSpeed(3d);
        source.MovementSettings.TrySetAcceleration(2d);
        env.Mouse.TrySetNativeSensorResolutionPpi(50);

        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new MovementPropertiesViewModel(new FakeTranslationService(), vm);

        env.RaiseWorktopModelChanged();
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(vm.Nodes.ElementAt(0));

        bool notified = false;
        tool.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(tool.EstimatedMovementTimeMs))
                notified = true;
        };

        env.Mouse.TrySetNativeSensorResolutionPpi(100);

        Assert.True(notified);
        Assert.Equal(2d * 0.94d / (Math.Sqrt(12.76d) + 3d) * 1000d,
                     tool.EstimatedMovementTimeMs, 6);
    }

    [Fact]
    public void MovementPropertiesToolSavesAndResetsWheelDraft()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new MovementPropertiesViewModel(new FakeTranslationService(), vm);

        vm.OnCanvasPressed(new ModelsPoint(110, 110));
        WorktopNode node = Assert.Single(env.WorktopModel.Nodes);
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(Assert.Single(vm.Nodes));

        tool.WheelBeforeMovementText = "-3";
        Assert.True(tool.HasChanges);
        Assert.True(tool.SaveCommand.CanExecute(null));
        tool.SaveCommand.Execute(null);

        Assert.Equal(-3, node.MovementSettings.WheelBeforeMovement);
        Assert.False(tool.HasChanges);

        tool.WheelBeforeMovementText = "-9";
        Assert.True(tool.ResetCommand.CanExecute(null));
        tool.ResetCommand.Execute(null);

        Assert.Equal("-3", tool.WheelBeforeMovementText);

        tool.WheelBeforeMovementText = "abc";
        Assert.True(tool.HasWheelBeforeMovementError);
        Assert.False(tool.HasChanges);
        Assert.False(tool.SaveCommand.CanExecute(null));
    }

    [Fact]
    public void MovementPropertiesToolSavesAndResetsRaisedState()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new MovementPropertiesViewModel(new FakeTranslationService(), vm);

        vm.OnCanvasPressed(new ModelsPoint(110, 110));
        WorktopNode node = Assert.Single(env.WorktopModel.Nodes);
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(Assert.Single(vm.Nodes));

        Assert.False(tool.IsRaised);

        tool.IsRaised = true;
        Assert.True(tool.HasChanges);
        Assert.True(tool.SaveCommand.CanExecute(null));
        tool.SaveCommand.Execute(null);

        Assert.True(node.MovementSettings.IsRaised);
        Assert.False(tool.HasChanges);

        tool.IsRaised = false;
        Assert.True(tool.HasChanges);
        tool.ResetCommand.Execute(null);

        Assert.True(tool.IsRaised);
        Assert.True(node.MovementSettings.IsRaised);
        Assert.False(tool.HasChanges);
    }
}
