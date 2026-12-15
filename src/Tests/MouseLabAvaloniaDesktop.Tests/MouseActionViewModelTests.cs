using System;
using System.Globalization;
using System.IO;
using System.Linq;
using MouseLabAvaloniaDesktop.Models.DTO;
using MouseLabAvaloniaDesktop.Models.Settings;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.Services.Implementations;
using MouseLabAvaloniaDesktop.Services.Implementations.Dock;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;
using Xunit;
using ModelsPoint = MouseLabAvaloniaDesktop.Models.Point;

namespace MouseLabAvaloniaDesktop.Tests;

public class MouseActionViewModelTests
{
    [Fact]
    public void ProjectRoundTripsButtonEventActions()
    {
        string path = Path.Combine(Path.GetTempPath(), $"mouselab-{Guid.NewGuid():N}.json");
        try
        {
            File.Create(path).Close();
            var env = new ModelingEnv(new MatrixRandomizer());
            var service = new ProjectService(new UiSettings(), new ModelingSettings(), env, new DockLayoutService());
            WorktopNode node = env.WorktopModel.AddNode(10, 20, "0");
            var action = new ButtonEventAction
            {
                Buttons = Buttons.Left,
                ButtonAction = ButtonActions.Pressed
            };
            action.TrySetTime(12.5d);
            action.TrySetWheel(-3);
            action.TrySetWheelSpeed(2.5d);
            Assert.True(node.MovementSettings.AddAction(action));

            service.SaveTo(path);

            var loadedEnv = new ModelingEnv(new MatrixRandomizer());
            var loadedService = new ProjectService(
                new UiSettings(), new ModelingSettings(), loadedEnv, new DockLayoutService());
            loadedService.Load(path);
            ButtonEventAction loaded = Assert.Single(
                Assert.Single(loadedEnv.WorktopModel.Nodes).MovementSettings.Actions);

            Assert.Equal(Buttons.Left, loaded.Buttons);
            Assert.Equal(ButtonActions.Pressed, loaded.ButtonAction);
            Assert.Equal(12.5d, loaded.TimeMs);
            Assert.Equal(-3, loaded.Wheel);
            Assert.Equal(2.5d, loaded.WheelSpeedUnitsPerSecond);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    [Fact]
    public void LoadingMovementSettingsClampsActionsToLimit()
    {
        var dto = new MovementSettingsDto();
        for (int i = 0; i < 513; i++)
            dto.Actions.Add(new ButtonEventActionDto { TimeMs = i });

        var settings = new MovementSettings();

        settings.LoadDto(dto);

        Assert.Equal(512, settings.Actions.Count);
    }

    [Fact]
    public void ActionViewModelAppliesEditsImmediately()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new MovementPropertiesViewModel(new FakeTranslationService(), vm);

        vm.OnCanvasPressed(new ModelsPoint(110, 110));
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(Assert.Single(vm.Nodes));

        tool.AddActionCommand.Execute(null);
        ButtonEventActionViewModel item = Assert.Single(tool.Actions);

        item.Buttons = Buttons.Right;
        item.ButtonAction = ButtonActions.Pressed;
        item.TimeMsText = 12.5d.ToString(CultureInfo.CurrentCulture);
        item.WheelText = "-3";
        item.WheelSpeedText = 2.5d.ToString(CultureInfo.CurrentCulture);

        ButtonEventAction model = Assert.Single(
            Assert.Single(env.WorktopModel.Nodes).MovementSettings.Actions);

        Assert.Equal(Buttons.Right, model.Buttons);
        Assert.Equal(ButtonActions.Pressed, model.ButtonAction);
        Assert.Equal(12.5d, model.TimeMs);
        Assert.Equal(-3, model.Wheel);
        Assert.Equal(2.5d, model.WheelSpeedUnitsPerSecond);

        item.TimeMsText = "abc";

        Assert.True(item.HasTimeError);
        Assert.Equal(12.5d, model.TimeMs);
    }

    [Fact]
    public void ActionListCommandsRespectLimitAndSelection()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new MovementPropertiesViewModel(new FakeTranslationService(), vm);

        vm.OnCanvasPressed(new ModelsPoint(110, 110));
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(Assert.Single(vm.Nodes));

        Assert.False(tool.RemoveActionCommand.CanExecute(null));
        Assert.True(tool.AddActionCommand.CanExecute(null));

        tool.AddActionCommand.Execute(null);
        tool.SelectedAction = Assert.Single(tool.Actions);
        Assert.True(tool.RemoveActionCommand.CanExecute(null));

        tool.RemoveActionCommand.Execute(null);
        Assert.Empty(tool.Actions);
        Assert.Empty(Assert.Single(env.WorktopModel.Nodes).MovementSettings.Actions);

        for (int i = 0; i < 512; i++)
            tool.AddActionCommand.Execute(null);

        Assert.Equal(512, tool.Actions.Count);
        Assert.False(tool.AddActionCommand.CanExecute(null));
    }

    [Fact]
    public void ActionViewModelTruncationFlagTracksTimeEdits()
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

        tool.AddActionCommand.Execute(null);
        ButtonEventActionViewModel item = Assert.Single(tool.Actions);
        Assert.False(tool.HasActionTruncation);

        item.TimeMsText = "600";
        Assert.True(tool.HasActionTruncation);

        item.TimeMsText = "100";
        Assert.False(tool.HasActionTruncation);
    }

    [Fact]
    public void ActionViewModelMapsLocalizedOptionsToEnums()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        using var vm = new WorktopViewModel(new FakeTranslationService(), env, new ModelingSettings());
        using var tool = new MovementPropertiesViewModel(new FakeTranslationService(), vm);

        vm.OnCanvasPressed(new ModelsPoint(110, 110));
        vm.SetMode(WorkspaceMode.SelectAndMove);
        vm.SelectNode(Assert.Single(vm.Nodes));

        tool.AddActionCommand.Execute(null);
        ButtonEventActionViewModel item = Assert.Single(tool.Actions);
        ButtonEventAction model = Assert.Single(
            Assert.Single(env.WorktopModel.Nodes).MovementSettings.Actions);

        item.SelectedButton = item.ButtonOptions.First(option => option.Value == Buttons.Right);
        Assert.Equal(Buttons.Right, model.Buttons);

        item.Buttons = Buttons.Middle;
        Assert.Equal(Buttons.Middle, item.SelectedButton.Value);

        item.SelectedButtonAction = item.ButtonActionOptions.First(
            option => option.Value == ButtonActions.Pressed);
        Assert.Equal(ButtonActions.Pressed, model.ButtonAction);
    }
}
