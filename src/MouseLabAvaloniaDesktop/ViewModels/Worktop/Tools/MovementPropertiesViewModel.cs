using System;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using MouseLabAvaloniaDesktop.Models.Mouse;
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
        nameof(HasDelayError)
    ];

    private readonly VirtualMouse _mouse;

    private NodeViewModel? _current;
    private MovementSettings? _settings;
    private string _initialSpeedText = string.Empty;
    private string _accelerationText = string.Empty;
    private string _delayText = string.Empty;
    private bool _dirty;
    private bool _loading;

    public MovementPropertiesViewModel(ITranslationService translation, WorktopViewModel worktop)
        : base(translation, worktop)
    {
        _mouse = worktop.Mouse;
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

    public bool HasInitialSpeedError =>
        !TryValidateDouble(_initialSpeedText, MovementSettings.IsValidInitialSpeed, out _);

    public bool HasAccelerationError =>
        !TryValidateDouble(_accelerationText, MovementSettings.IsValidAcceleration, out _);

    public bool HasDelayError => !TryValidateInt(_delayText, out _);

    public bool HasErrors => HasInitialSpeedError || HasAccelerationError || HasDelayError;

    public bool HasSelection => _current is not null;

    public bool HasChanges
    {
        get
        {
            if (_current is null || _settings is null || !_dirty || HasErrors
                || !TryValidateDouble(_initialSpeedText, MovementSettings.IsValidInitialSpeed,
                                      out double initialSpeed)
                || !TryValidateDouble(_accelerationText, MovementSettings.IsValidAcceleration,
                                      out double acceleration)
                || !TryValidateInt(_delayText, out int delayMs))
                return false;

            return initialSpeed != _settings.InitialSpeed
                || acceleration != _settings.Acceleration
                || delayMs != _settings.DelayMs;
        }
    }

    public double FinalSpeed => _current is null ? 0d : Worktop.GetFinalSpeed(_current);

    protected override void OnWorktopPropertyChanged(string? propertyName)
    {
        if (propertyName == nameof(WorktopViewModel.SelectedNode)
            || propertyName == nameof(WorktopViewModel.WorktopPosition))
        {
            Load();
        }
        else if (propertyName == nameof(WorktopViewModel.SelectedConnection))
        {
            OnPropertyChanged(nameof(FinalSpeed));
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Unsubscribe();
            _mouse.PropertyChanged -= Mouse_PropertyChanged;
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
            ParseInt(_delayText));
        Load();
    }

    [RelayCommand(CanExecute = nameof(CanReset))]
    private void Reset() => Load();

    private bool CanSave() => HasChanges;

    private bool CanReset() => HasChanges;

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

        _initialSpeedText = Format(_settings?.InitialSpeed ?? MovementSettings.DefaultInitialSpeed);
        _accelerationText = Format(_settings?.Acceleration ?? MovementSettings.DefaultAcceleration);
        _delayText = (_settings?.DelayMs ?? MovementSettings.DefaultDelayMs)
            .ToString(CultureInfo.CurrentCulture);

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

    private void NotifyState()
    {
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged(nameof(HasChanges));
        OnPropertyChanged(nameof(FinalSpeed));

        foreach (string propertyName in ErrorProperties)
            OnPropertyChanged(propertyName);

        SaveCommand.NotifyCanExecuteChanged();
        ResetCommand.NotifyCanExecuteChanged();
    }

    private void Unsubscribe()
    {
        if (_current is not null)
            _current.PropertyChanged -= Observed_PropertyChanged;

        if (_settings is not null)
            _settings.PropertyChanged -= Settings_PropertyChanged;
    }

    private void Observed_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(NodeViewModel.X) or nameof(NodeViewModel.Y))
            OnPropertyChanged(nameof(FinalSpeed));
    }

    private void Mouse_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(VirtualMouse.NativeSensorResolutionPpi))
            OnPropertyChanged(nameof(FinalSpeed));
    }

    private void Settings_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_dirty)
            OnPropertyChanged(nameof(FinalSpeed));
        else
            Load();
    }

    private static bool TryValidateDouble(
        string? text, Func<double, bool> isValid, out double value) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
        && isValid(value);

    private static bool TryValidateInt(string? text, out int value) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value)
        && MovementSettings.IsValidDelayMs(value);

    private static double ParseDouble(string text) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
            ? value
            : 0d;

    private static int ParseInt(string text) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value) ? value : 0;

    private static string Format(double value) => value.ToString(CultureInfo.CurrentCulture);
}
