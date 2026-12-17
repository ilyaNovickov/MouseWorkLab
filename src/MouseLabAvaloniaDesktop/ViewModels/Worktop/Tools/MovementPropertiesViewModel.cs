using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.Mouse;
using MouseLabAvaloniaDesktop.Models.Translated;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;

public partial class MovementPropertiesViewModel : WorktopToolViewModel
{
    private static readonly string[] ErrorProperties =
    [
        nameof(HasInitialSpeedError),
        nameof(HasAccelerationError),
        nameof(HasDelayError),
        nameof(HasWheelBeforeMovementError)
    ];

    private readonly VirtualMouse _mouse;
    private readonly List<ButtonOption> _buttonOptions;
    private readonly List<ButtonActionOption> _buttonActionOptions;

    private NodeViewModel? _current;
    private MovementProperties? _settings;
    private string _initialSpeedText = string.Empty;
    private string _accelerationText = string.Empty;
    private string _delayText = string.Empty;
    private string _wheelBeforeMovementText = string.Empty;
    private bool _isRaised;
    private readonly ObservableCollection<ButtonEventActionViewModel> _actions = new();
    private ButtonEventActionViewModel? _selectedAction;
    private bool _dirty;
    private bool _loading;

    public MovementPropertiesViewModel(ITranslationService translation, WorktopViewModel worktop)
        : base(translation, worktop)
    {
        _mouse = worktop.Mouse;
        _buttonOptions =
        [
            new ButtonOption(Strings.Observe_MovementButtonNone(), Buttons.None),
            new ButtonOption(Strings.Observe_MovementButtonLeft(), Buttons.Left),
            new ButtonOption(Strings.Observe_MovementButtonRight(), Buttons.Right),
            new ButtonOption(Strings.Observe_MovementButtonMiddle(), Buttons.Middle)
        ];
        _buttonActionOptions =
        [
            new ButtonActionOption(Strings.Observe_MovementButtonPressed(), ButtonActions.Pressed),
            new ButtonActionOption(Strings.Observe_MovementButtonRelease(), ButtonActions.Release)
        ];
        _mouse.PropertyChanged += Mouse_PropertyChanged;
        Load();
    }

    public string InitialSpeedText
    {
        get => _initialSpeedText;
        set
        {
            if (SetProperty(ref _initialSpeedText, value))
                OnDraftChanged();
        }
    }

    public string AccelerationText
    {
        get => _accelerationText;
        set
        {
            if (SetProperty(ref _accelerationText, value))
                OnDraftChanged();
        }
    }

    public string DelayText
    {
        get => _delayText;
        set
        {
            if (SetProperty(ref _delayText, value))
                OnDraftChanged();
        }
    }

    public string WheelBeforeMovementText
    {
        get => _wheelBeforeMovementText;
        set
        {
            if (SetProperty(ref _wheelBeforeMovementText, value))
                OnDraftChanged();
        }
    }

    public bool IsRaised
    {
        get => _isRaised;
        set
        {
            if (SetProperty(ref _isRaised, value))
                OnDraftChanged();
        }
    }

    public bool HasInitialSpeedError =>
        !TryValidateDouble(_initialSpeedText, MovementProperties.IsValidInitialSpeed, out _);

    public bool HasAccelerationError =>
        !TryValidateDouble(_accelerationText, MovementProperties.IsValidAcceleration, out _);

    public bool HasDelayError => !TryValidateInt(_delayText, out _);

    public bool HasWheelBeforeMovementError =>
        !int.TryParse(_wheelBeforeMovementText, NumberStyles.Integer, CultureInfo.CurrentCulture, out _);

    public bool HasErrors => HasInitialSpeedError || HasAccelerationError
        || HasDelayError || HasWheelBeforeMovementError;

    public bool HasSelection => _current is not null;

    public bool HasChanges
    {
        get
        {
            if (_current is null || _settings is null || !_dirty || HasErrors
                || !TryValidateDouble(_initialSpeedText, MovementProperties.IsValidInitialSpeed,
                                      out double initialSpeed)
                || !TryValidateDouble(_accelerationText, MovementProperties.IsValidAcceleration,
                                      out double acceleration)
                || !TryValidateInt(_delayText, out int delayMs)
                || !int.TryParse(_wheelBeforeMovementText, NumberStyles.Integer,
                                 CultureInfo.CurrentCulture, out int wheelBeforeMovement))
                return false;

            return initialSpeed != _settings.InitialSpeed
                || acceleration != _settings.Acceleration
                || delayMs != _settings.DelayMs
                || wheelBeforeMovement != _settings.WheelBeforeMovement
                || _isRaised != _settings.IsRaised;
        }
    }

    public double FinalSpeed => _current is null ? 0d : Worktop.GetFinalSpeed(_current);

    public double EstimatedMovementTimeMs =>
        _current is null ? 0d : Worktop.GetEstimatedMovementTimeMs(_current);

    public bool HasActionTruncation =>
        _current is not null && Worktop.IsActionListTruncated(_current);

    public IReadOnlyCollection<ButtonEventActionViewModel> Actions => _actions;

    public ButtonEventActionViewModel? SelectedAction
    {
        get => _selectedAction;
        set
        {
            if (!SetProperty(ref _selectedAction, value))
                return;

            RemoveActionCommand.NotifyCanExecuteChanged();
        }
    }

    protected override void OnWorktopPropertyChanged(string? propertyName)
    {
        if (propertyName == nameof(WorktopViewModel.SelectedNode)
            || propertyName == nameof(WorktopViewModel.WorktopPosition))
        {
            Load();
        }
        else if (propertyName == nameof(WorktopViewModel.SelectedConnection))
        {
            NotifyComputed();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Unsubscribe();
            _mouse.PropertyChanged -= Mouse_PropertyChanged;

            foreach (ButtonOption option in _buttonOptions)
                option.Dispose();

            foreach (ButtonActionOption option in _buttonActionOptions)
                option.Dispose();
        }

        base.Dispose(disposing);
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        if (_current is null || !CanSave())
            return;

        Worktop.ApplyMovementSettings(
            _current,
            ParseDouble(_initialSpeedText),
            ParseDouble(_accelerationText),
            ParseInt(_delayText),
            ParseInt(_wheelBeforeMovementText),
            _isRaised);
        Load();
    }

    [RelayCommand(CanExecute = nameof(CanReset))]
    private void Reset() => Load();

    [RelayCommand(CanExecute = nameof(CanAddAction))]
    private void AddAction()
    {
        if (_current is null || !Worktop.AddMovementAction(_current, new ButtonEventAction()))
            return;

        SelectedAction = _actions.LastOrDefault();
    }

    [RelayCommand(CanExecute = nameof(CanRemoveAction))]
    private void RemoveAction()
    {
        if (_current is null || SelectedAction is null)
            return;

        Worktop.RemoveMovementAction(_current, SelectedAction.Model);
    }

    private bool CanSave() => HasChanges;

    private bool CanReset() => HasChanges;

    private bool CanAddAction() => _current is not null && _settings is not null
        && _settings.Actions.Count < MovementProperties.MaxActions;

    private bool CanRemoveAction() => SelectedAction is not null;

    private void Load()
    {
        _loading = true;
        _dirty = false;
        Unsubscribe();

        _current = Worktop.SelectedNode;
        _settings = _current is null ? null : Worktop.GetMovementSettings(_current);

        if (_current is not null)
            _current.PropertyChanged += Observed_PropertyChanged;

        if (_settings is not null)
            _settings.PropertyChanged += Settings_PropertyChanged;

        _initialSpeedText = Format(_settings?.InitialSpeed ?? MovementProperties.DefaultInitialSpeed);
        _accelerationText = Format(_settings?.Acceleration ?? MovementProperties.DefaultAcceleration);
        _delayText = (_settings?.DelayMs ?? MovementProperties.DefaultDelayMs)
            .ToString(CultureInfo.CurrentCulture);
        _wheelBeforeMovementText = (_settings?.WheelBeforeMovement
            ?? MovementProperties.DefaultWheelBeforeMovement).ToString(CultureInfo.CurrentCulture);
        _isRaised = _settings?.IsRaised ?? MovementProperties.DefaultIsRaised;

        RebuildActions();

        _loading = false;
        NotifyState();
    }

    private void OnDraftChanged()
    {
        if (_loading)
            return;

        _dirty = true;
        NotifyState();
    }

    private void NotifyComputed()
    {
        OnPropertyChanged(nameof(FinalSpeed));
        OnPropertyChanged(nameof(EstimatedMovementTimeMs));
        OnPropertyChanged(nameof(HasActionTruncation));
    }

    private void NotifyState()
    {
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged(nameof(HasChanges));
        OnPropertyChanged(nameof(IsRaised));
        NotifyComputed();

        foreach (string propertyName in ErrorProperties)
            OnPropertyChanged(propertyName);

        SaveCommand.NotifyCanExecuteChanged();
        ResetCommand.NotifyCanExecuteChanged();
        AddActionCommand.NotifyCanExecuteChanged();
        RemoveActionCommand.NotifyCanExecuteChanged();
    }

    private void Unsubscribe()
    {
        if (_current is not null)
            _current.PropertyChanged -= Observed_PropertyChanged;

        if (_settings is not null)
            _settings.PropertyChanged -= Settings_PropertyChanged;
    }

    private void RebuildActions()
    {
        foreach (ButtonEventActionViewModel item in _actions)
            item.PropertyChanged -= Action_PropertyChanged;

        _actions.Clear();

        if (_settings is not null)
        {
            foreach (ButtonEventAction action in _settings.Actions)
            {
                var item = new ButtonEventActionViewModel(
                    action, _buttonOptions, _buttonActionOptions);
                item.PropertyChanged += Action_PropertyChanged;
                _actions.Add(item);
            }
        }

        if (SelectedAction is not null && !_actions.Contains(SelectedAction))
            SelectedAction = null;

        OnPropertyChanged(nameof(Actions));
        OnPropertyChanged(nameof(HasActionTruncation));
        AddActionCommand.NotifyCanExecuteChanged();
        RemoveActionCommand.NotifyCanExecuteChanged();
    }

    private void Action_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ButtonEventActionViewModel.TimeMsText))
            OnPropertyChanged(nameof(HasActionTruncation));
    }

    private void Observed_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(NodeViewModel.X) or nameof(NodeViewModel.Y))
            NotifyComputed();
    }

    private void Mouse_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(VirtualMouse.NativeSensorResolutionPpi))
            NotifyComputed();
    }

    private void Settings_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MovementProperties.Actions))
        {
            if (!_dirty)
                RebuildActions();

            return;
        }

        if (_dirty)
            NotifyComputed();
        else
            Load();
    }

    private static bool TryValidateDouble(
        string? text, Func<double, bool> isValid, out double value) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
        && isValid(value);

    private static bool TryValidateInt(string? text, out int value) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value)
        && MovementProperties.IsValidDelayMs(value);

    private static double ParseDouble(string text) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
            ? value
            : 0d;

    private static int ParseInt(string text) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value) ? value : 0;

    private static string Format(double value) => value.ToString(CultureInfo.CurrentCulture);
}
