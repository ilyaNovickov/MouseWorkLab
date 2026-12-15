using System;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using MouseLabAvaloniaDesktop.Models.Worktop;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;

public sealed partial class ButtonEventActionViewModel : ObservableObject
{
    private readonly ButtonEventAction _action;

    private string _timeMsText;
    private string _wheelText;
    private string _wheelSpeedText;
    private bool _hasTimeError;
    private bool _hasWheelError;
    private bool _hasWheelSpeedError;

    public ButtonEventActionViewModel(ButtonEventAction action)
    {
        _action = action;
        _timeMsText = Format(action.TimeMs);
        _wheelText = action.Wheel.ToString(CultureInfo.CurrentCulture);
        _wheelSpeedText = Format(action.WheelSpeedUnitsPerSecond);
    }

    public ButtonEventAction Model => _action;

    public Buttons Buttons
    {
        get => _action.Buttons;
        set
        {
            if (_action.Buttons == value)
                return;

            _action.Buttons = value;
            OnPropertyChanged();
        }
    }

    public ButtonActions ButtonAction
    {
        get => _action.ButtonAction;
        set
        {
            if (_action.ButtonAction == value)
                return;

            _action.ButtonAction = value;
            OnPropertyChanged();
        }
    }

    public string TimeMsText
    {
        get => _timeMsText;
        set
        {
            if (_timeMsText == value)
                return;

            _timeMsText = value;

            if (double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out double parsed)
                && ButtonEventAction.IsValidTime(parsed))
            {
                _action.TrySetTime(parsed);
                SetError(ref _hasTimeError, nameof(HasTimeError), false);
            }
            else
            {
                SetError(ref _hasTimeError, nameof(HasTimeError), true);
            }

            OnPropertyChanged(nameof(TimeMsText));
        }
    }

    public string WheelText
    {
        get => _wheelText;
        set
        {
            if (_wheelText == value)
                return;

            _wheelText = value;

            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out int parsed)
                && ButtonEventAction.IsValidWheel(parsed))
            {
                _action.TrySetWheel(parsed);
                SetError(ref _hasWheelError, nameof(HasWheelError), false);
            }
            else
            {
                SetError(ref _hasWheelError, nameof(HasWheelError), true);
            }

            OnPropertyChanged(nameof(WheelText));
        }
    }

    public string WheelSpeedText
    {
        get => _wheelSpeedText;
        set
        {
            if (_wheelSpeedText == value)
                return;

            _wheelSpeedText = value;

            if (double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out double parsed)
                && ButtonEventAction.IsValidWheelSpeed(parsed))
            {
                _action.TrySetWheelSpeed(parsed);
                SetError(ref _hasWheelSpeedError, nameof(HasWheelSpeedError), false);
            }
            else
            {
                SetError(ref _hasWheelSpeedError, nameof(HasWheelSpeedError), true);
            }

            OnPropertyChanged(nameof(WheelSpeedText));
        }
    }

    public bool HasTimeError => _hasTimeError || _action.HasTimeError;

    public bool HasWheelError => _hasWheelError || _action.HasWheelError;

    public bool HasWheelSpeedError => _hasWheelSpeedError || _action.HasWheelSpeedError;

    public bool IsValid => !HasTimeError && !HasWheelError && !HasWheelSpeedError;

    private static string Format(double value) => value.ToString(CultureInfo.CurrentCulture);

    private void SetError(ref bool field, string propertyName, bool value)
    {
        if (field == value)
            return;

        field = value;
        OnPropertyChanged(propertyName);
        OnPropertyChanged(nameof(IsValid));
    }
}
