using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MouseLabAvaloniaDesktop.Models.Worktop;

public enum Buttons
{
    None = 0b000,
    Left = 0b001,
    Right = 0b010,
    Middle = 0b100
}

public enum ButtonActions
{
    Pressed,
    Release
}

public class ButtonEventAction : ObservableObject//, IDataTransferObject<MovementSettingsDto>
{
    #region Const
    public const Buttons DefaultButton = Buttons.None;

    public const ButtonActions DefaultButtonAction = ButtonActions.Release;

    public const double DefaultTimeMs = 0;

    public const int DefaultWheel = 0;

    public const double DefaultWheelChangeSpeedUnitPerSec = 0;
    #endregion

    #region Ranges

    public const double MinTimeMs = 0;

    public const double MaxTimeMs = (double)short.MaxValue;

    public const int MinWheel = sbyte.MinValue;

    public const int MaxWheel = sbyte.MaxValue;

    public const double MaxWheelChangeSpeedUnitPerSec = 10d;

    public const double MinWheelChangeSpeedUnitPerSec = 0d;
    #endregion


    private Buttons _button = DefaultButton;

    private ButtonActions _buttonAction = DefaultButtonAction;

    private double _timeMs = DefaultTimeMs;

    private int _wheel = DefaultWheel;

    private double _wheelSpeedUnitPerSec = DefaultWheelChangeSpeedUnitPerSec;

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

    public double WheelSpeedUnitPerSec
    {
        get => _wheelSpeedUnitPerSec;
        private set => SetProperty(ref _wheelSpeedUnitPerSec, value);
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

    public static bool IsValidWheelSpeed(double value) => MinWheelChangeSpeedUnitPerSec <= value && value <= MaxWheelChangeSpeedUnitPerSec;
    #endregion

    #region TrySet
    public bool TrySetTime(double value) =>
            TrySet(value, IsValidTime, ref _hasTimeError, nameof(HasTimeError), x => TimeMs = x);

    public bool TrySetWheel(int value) =>
            TrySet(value, IsValidWheel, ref _hasWheelError, nameof(HasWheelError), x => Wheel = x);

    public bool TrySetWheelSpeed(double value) =>
            TrySet(value, IsValidWheelSpeed, ref _hasWheelSpeedError, nameof(HasWheelSpeedError), x => WheelSpeedUnitPerSec = x);
    #endregion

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

    /*
        public MouseDto ToDto() => new()
        {
            CpiDpi = CpiDpi,
            PollingIntervalMs = PollingIntervalMs,
            NativeSensorResolutionPpi = NativeSensorResolutionPpi,
            SensorResolutionPx = SensorResolutionPx,
            TemplateSizePx = TemplateSizePx,
            SearchIntervalPx = SearchIntervalPx,
            MaxAccelerationG = MaxAccelerationG,
            SensorFps = SensorFps
        };

        public void LoadDto(MouseDto value)
        {
            TrySetCpiDpi(value.CpiDpi);
            TrySetPollingIntervalMs(value.PollingIntervalMs);
            TrySetNativeSensorResolutionPpi(value.NativeSensorResolutionPpi);
            TrySetSensorResolutionPx(value.SensorResolutionPx);
            TrySetTemplateSizePx(value.TemplateSizePx);
            TrySetSearchIntervalPx(value.SearchIntervalPx);
            TrySetMaxAccelerationG(value.MaxAccelerationG);
            TrySetSensorFps(value.SensorFps);
        }
        */
}
