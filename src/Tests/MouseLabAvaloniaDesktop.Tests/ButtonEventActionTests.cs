using System;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.Services.Implementations;
using Xunit;

namespace MouseLabAvaloniaDesktop.Tests;

public class ButtonEventActionTests
{
    [Fact]
    public void ButtonEventActionValidatesRanges()
    {
        var action = new ButtonEventAction();

        Assert.False(action.TrySetTime(-1d));
        Assert.True(action.HasTimeError);

        Assert.False(action.TrySetWheel((int)sbyte.MaxValue + 1));
        Assert.True(action.HasWheelError);

        Assert.False(action.TrySetWheelSpeed(-1d));
        Assert.True(action.HasWheelSpeedError);

        Assert.True(action.TrySetTime(10d));
        Assert.True(action.TrySetWheel(3));
        Assert.True(action.TrySetWheelSpeed(2.5d));

        Assert.True(action.IsValid);
        Assert.Equal(10d, action.TimeMs);
        Assert.Equal(3, action.Wheel);
        Assert.Equal(2.5d, action.WheelSpeedUnitsPerSecond);
    }

    [Fact]
    public void MovementSettingsTracksActionListAndTotalTime()
    {
        var settings = new MovementProperties();
        Assert.Empty(settings.Actions);
        Assert.Equal(0d, settings.GetTotalActionsTimeMs(), 6);

        var first = new ButtonEventAction();
        first.TrySetTime(10d);
        var second = new ButtonEventAction();
        second.TrySetTime(15.5d);

        settings.AddAction(first);
        settings.AddAction(second);

        Assert.Equal(2, settings.Actions.Count);
        Assert.Equal(25.5d, settings.GetTotalActionsTimeMs(), 6);

        settings.RemoveAction(first);

        Assert.Single(settings.Actions);
        Assert.Equal(15.5d, settings.GetTotalActionsTimeMs(), 6);

        settings.ClearActions();

        Assert.Empty(settings.Actions);
        Assert.Equal(0d, settings.GetTotalActionsTimeMs(), 6);
    }

    [Fact]
    public void ActionListTruncationUsesEstimatedMovementTime()
    {
        var env = new ModelingEnv(new MatrixRandomizer());
        WorktopNode source = env.WorktopModel.AddNode(10, 20, "0");
        WorktopNode target = env.WorktopModel.AddNode(110, 20, "1");
        env.WorktopModel.Connect(source.Id, target.Id);
        source.MovementSettings.TrySetInitialSpeed(3d);
        source.MovementSettings.TrySetAcceleration(2d);

        double travelMs = 2d * 1.88d / (Math.Sqrt(16.52d) + 3d) * 1000d;
        Assert.True(travelMs > 300d && travelMs < 600d);
        Assert.False(env.WorktopModel.IsActionListTruncated(source.Id, 50d));

        var first = new ButtonEventAction();
        first.TrySetTime(300d);
        source.MovementSettings.AddAction(first);

        Assert.False(env.WorktopModel.IsActionListTruncated(source.Id, 50d));

        var second = new ButtonEventAction();
        second.TrySetTime(300d);
        source.MovementSettings.AddAction(second);

        Assert.True(env.WorktopModel.IsActionListTruncated(source.Id, 50d));
    }

    [Fact]
    public void MovementSettingsStopsAddingActionsAtLimit()
    {
        var settings = new MovementProperties();

        for (int i = 0; i < 512; i++)
            Assert.True(settings.AddAction(new ButtonEventAction()));

        Assert.False(settings.AddAction(new ButtonEventAction()));
        Assert.Equal(512, settings.Actions.Count);
    }
}
