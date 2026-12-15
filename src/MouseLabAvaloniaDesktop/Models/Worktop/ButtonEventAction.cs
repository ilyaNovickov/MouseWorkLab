using System;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using MouseLabAvaloniaDesktop.Models.DTO;

namespace MouseLabAvaloniaDesktop.Models.Worktop;

[JsonConverter(typeof(JsonStringEnumConverter<Buttons>))]
public enum Buttons
{
    None = 0b000,
    Left = 0b001,
    Right = 0b010,
    Middle = 0b100
}

[JsonConverter(typeof(JsonStringEnumConverter<ButtonActions>))]
public enum ButtonActions
{
    Pressed,
    Release
}

public sealed class ButtonEventAction : ObservableObject, IDataTransferObject<ButtonEventActionDto>
{
    #region Const
    public const Buttons DefaultButton = Buttons.None;

    public const ButtonActions DefaultButtonAction = ButtonActions.Release;

    public const double DefaultTimeMs = 0;

    public const int DefaultWheel = 0;

    public const double DefaultWheelSpeedUnitsPerSecond = 0;
    #endregion

    #region Ranges

    public const double MinTimeMs = 0;

    public const double MaxTimeMs = (double)short.MaxValue;

    public const int MinWheel = sbyte.MinValue;

    public const int MaxWheel = sbyte.MaxValue;

    public const double MaxWheelSpeedUnitsPerSecond = 10d;

    public const double MinWheelSpeedUnitsPerSecond = 0d;
    #endregion


    private Buttons _button = DefaultButton;

    private ButtonActions _buttonAction = DefaultButtonAction;

    private double _timeMs = DefaultTimeMs;

    private int _wheel = DefaultWheel;

    private double _wheelSpeedUnitsPerSecond = DefaultWheelSpeedUnitsPerSecond;

    public Buttons Buttons
    {
        get => _button;
        set
        {
            SetProperty(ref _button, value);
        }
    }

    public ButtonActions ButtonAction
    {
        get => _buttonAction;
        set
        {
            SetProperty(ref _buttonAction, value);
        }
    }

    public double TimeMs
    {
        get => _timeMs;
        private set => SetProperty(ref _timeMs, value);
    }

    public int Wheel
    {
        get => _wheel;
        private set => SetProperty(ref _wheel, value);
    }

    public double WheelSpeedUnitsPerSecond
    {
        get => _wheelSpeedUnitsPerSecond;
        private set => SetProperty(ref _wheelSpeedUnitsPerSecond, value);
    }

    #region Errors
    public bool IsValid => !HasTimeError && !HasWheelError && !HasWheelSpeedError;

    private bool _hasTimeError;

    private bool _hasWheelError;

    private bool _hasWheelSpeedError;

    public bool HasTimeError => _hasTimeError;

    public bool HasWheelError => _hasWheelError;

    public bool HasWheelSpeedError => _hasWheelSpeedError;

    public static bool IsValidTime(double value) => MinTimeMs <= value && value <= MaxTimeMs;

    public static bool IsValidWheel(int value) => MinWheel <= value && value <= MaxWheel;

    public static bool IsValidWheelSpeed(double value) => MinWheelSpeedUnitsPerSecond <= value && value <= MaxWheelSpeedUnitsPerSecond;
    #endregion

    #region TrySet
    public bool TrySetTime(double value) =>
            TrySet(value, IsValidTime, ref _hasTimeError, nameof(HasTimeError), x => TimeMs = x);

    public bool TrySetWheel(int value) =>
            TrySet(value, IsValidWheel, ref _hasWheelError, nameof(HasWheelError), x => Wheel = x);

    public bool TrySetWheelSpeed(double value) =>
            TrySet(value, IsValidWheelSpeed, ref _hasWheelSpeedError, nameof(HasWheelSpeedError), x => WheelSpeedUnitsPerSecond = x);
    #endregion

    public ButtonEventActionDto ToDto() => new()
    {
        Button = Buttons,
        ButtonAction = ButtonAction,
        TimeMs = TimeMs,
        Wheel = Wheel,
        WheelSpeedUnitsPerSecond = WheelSpeedUnitsPerSecond
    };

    public void LoadDto(ButtonEventActionDto value)
    {
        Buttons = value.Button;
        ButtonAction = value.ButtonAction;
        TrySetTime(value.TimeMs);
        TrySetWheel(value.Wheel);
        TrySetWheelSpeed(value.WheelSpeedUnitsPerSecond);
    }

    private bool TrySet<T>(T value, Func<T, bool> isValid, ref bool hasError, string errorProperty, Action<T> assign)
    {
        if (!isValid(value))
        {
            SetError(ref hasError, errorProperty, true);
            return false;
        }

        assign(value);
        SetError(ref hasError, errorProperty, false);
        return true;
    }

    private void SetError(ref bool field, string propertyName, bool value)
    {
        if (field == value)
            return;
        field = value;
        OnPropertyChanged(propertyName);
        OnPropertyChanged(nameof(IsValid));
    }
}
