using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MouseLabAvaloniaDesktop.Models.Mouse;
using MouseLabAvaloniaDesktop.Services.Implementations;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels.Mouse;

public sealed partial class MouseViewModel : TranslatedViewModelBase, ISettingsSectionViewModel
{
    private static readonly string[] ErrorProperties =
    [
        nameof(HasCpiDpiError),
        nameof(HasPollingIntervalMsError),
        nameof(HasNativeSensorResolutionPpiError),
        nameof(HasSensorResolutionPxError),
        nameof(HasTemplateSizePxError),
        nameof(HasSearchIntervalPxError),
        nameof(HasMaxAccelerationGError),
        nameof(HasSensorFpsError)
    ];

    private readonly VirtualMouse _mouse;
    private readonly ProjectFileService _fileService;

    private string _cpiDpi = string.Empty;
    private string _pollingIntervalMs = string.Empty;
    private string _nativeSensorResolutionPpi = string.Empty;
    private string _sensorResolutionPx = string.Empty;
    private string _templateSizePx = string.Empty;
    private string _searchIntervalPx = string.Empty;
    private string _maxAccelerationG = string.Empty;
    private string _sensorFps = string.Empty;

    private bool _hasChanges;
    private bool _loading;

    public MouseViewModel(
        ITranslationService translation,
        ModelingEnv modelingEnv,
        ProjectFileService fileService)
        : base(translation)
    {
        _mouse = modelingEnv.Mouse;
        _fileService = fileService;
        LoadDrafts();
        InitialCpiDpi = _mouse.CpiDpi;
        InitialPollingIntervalMs = _mouse.PollingIntervalMs;
        InitialNativeSensorResolutionPpi = _mouse.NativeSensorResolutionPpi;
        InitialSensorResolutionPx = _mouse.SensorResolutionPx;
        InitialTemplateSizePx = _mouse.TemplateSizePx;
        InitialSearchIntervalPx = _mouse.SearchIntervalPx;
        InitialMaxAccelerationG = (decimal)_mouse.MaxAccelerationG;
        InitialSensorFps = _mouse.SensorFps;
        _mouse.PropertyChanged += Mouse_PropertyChanged;
    }

    public string CpiDpi
    {
        get => _cpiDpi;
        set => SetDraft(ref _cpiDpi, value, nameof(CpiDpi));
    }

    public string PollingIntervalMs
    {
        get => _pollingIntervalMs;
        set => SetDraft(ref _pollingIntervalMs, value, nameof(PollingIntervalMs));
    }

    public string NativeSensorResolutionPpi
    {
        get => _nativeSensorResolutionPpi;
        set => SetDraft(ref _nativeSensorResolutionPpi, value, nameof(NativeSensorResolutionPpi));
    }

    public string SensorResolutionPx
    {
        get => _sensorResolutionPx;
        set => SetDraft(ref _sensorResolutionPx, value, nameof(SensorResolutionPx));
    }

    public string TemplateSizePx
    {
        get => _templateSizePx;
        set => SetDraft(ref _templateSizePx, value, nameof(TemplateSizePx));
    }

    public string SearchIntervalPx
    {
        get => _searchIntervalPx;
        set => SetDraft(ref _searchIntervalPx, value, nameof(SearchIntervalPx));
    }

    public string MaxAccelerationG
    {
        get => _maxAccelerationG;
        set => SetDraft(ref _maxAccelerationG, value, nameof(MaxAccelerationG));
    }

    public string SensorFps
    {
        get => _sensorFps;
        set => SetDraft(ref _sensorFps, value, nameof(SensorFps));
    }

    public double MaxSpeedIps => _mouse.MaxSpeedIps;

    #region MaxMinConst

    public decimal CpiDpiMin => VirtualMouse.MinCpiDpi;

    public decimal CpiDpiMax => VirtualMouse.MaxCpiDpi;

    public decimal PollingIntervalMsMin => VirtualMouse.MinPollingIntervalMs;

    public decimal PollingIntervalMsMax => VirtualMouse.MaxPollingIntervalMs;

    public decimal NativeSensorResolutionPpiMin => VirtualMouse.MinNativeSensorResolutionPpi;

    public decimal NativeSensorResolutionPpiMax => VirtualMouse.MaxNativeSensorResolutionPpi;

    public decimal SensorResolutionPxMin => VirtualMouse.MinSensorResolutionPx;

    public decimal SensorResolutionPxMax => VirtualMouse.MaxSensorResolutionPx;

    public decimal TemplateSizePxMin => VirtualMouse.MinTemplateSizePx;

    public decimal TemplateSizePxMax => VirtualMouse.MaxTemplateSizePx;

    public decimal SearchIntervalPxMin => VirtualMouse.MinSearchIntervalPx;

    public decimal SearchIntervalPxMax => VirtualMouse.MaxSearchIntervalPx;

    public decimal MaxAccelerationGMin => (decimal)VirtualMouse.MinAccelerationG;

    public decimal MaxAccelerationGMax => (decimal)VirtualMouse.MaxAllowedAccelerationG;

    public decimal SensorFpsMin => VirtualMouse.MinSensorFps;

    public decimal SensorFpsMax => VirtualMouse.MaxSensorFps;

    #endregion

    public decimal? InitialCpiDpi { get; }

    public decimal? InitialPollingIntervalMs { get; }

    public decimal? InitialNativeSensorResolutionPpi { get; }

    public decimal? InitialSensorResolutionPx { get; }

    public decimal? InitialTemplateSizePx { get; }

    public decimal? InitialSearchIntervalPx { get; }

    public decimal? InitialMaxAccelerationG { get; }

    public decimal? InitialSensorFps { get; }

    public bool HasChanges => _hasChanges;

    public bool IsValid => !HasCpiDpiError && !HasPollingIntervalMsError
        && !HasNativeSensorResolutionPpiError && !HasSensorResolutionPxError
        && !HasTemplateSizePxError && !HasSearchIntervalPxError
        && !HasMaxAccelerationGError && !HasSensorFpsError;

    public bool HasCpiDpiError => !TryValidateInt(_cpiDpi, VirtualMouse.IsValidCpiDpi, out _);

    public bool HasPollingIntervalMsError =>
        !TryValidateInt(_pollingIntervalMs, VirtualMouse.IsValidPollingIntervalMs, out _);

    public bool HasNativeSensorResolutionPpiError =>
        !TryValidateInt(_nativeSensorResolutionPpi, VirtualMouse.IsValidNativeSensorResolutionPpi, out _);

    public bool HasSensorResolutionPxError =>
        !TryValidateInt(_sensorResolutionPx, VirtualMouse.IsValidSensorResolutionPx, out _);

    public bool HasTemplateSizePxError =>
        !TryValidateInt(_templateSizePx, VirtualMouse.IsValidTemplateSizePx, out _);

    public bool HasSearchIntervalPxError =>
        !TryValidateInt(_searchIntervalPx, VirtualMouse.IsValidSearchIntervalPx, out _);

    public bool HasMaxAccelerationGError =>
        !TryValidateDouble(_maxAccelerationG, VirtualMouse.IsValidMaxAccelerationG, out _);

    public bool HasSensorFpsError => !TryValidateInt(_sensorFps, VirtualMouse.IsValidSensorFps, out _);

    [RelayCommand(CanExecute = nameof(CanSave))]
    public async Task Save()
    {
        ApplyToModel();
        await _fileService.SaveAsync(T("FileDialog.SaveProjectTitle"), T("FileDialog.JsonFilter"));
    }

    [RelayCommand(CanExecute = nameof(CanReset))]
    public void Reset() => LoadDrafts();

    void ISettingsSectionViewModel.Save() => ApplyToModel();

    void ISettingsSectionViewModel.Reset() => LoadDrafts();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _mouse.PropertyChanged -= Mouse_PropertyChanged;

        base.Dispose(disposing);
    }

    private bool CanSave() => HasChanges && IsValid;

    private bool CanReset() => HasChanges;

    private void ApplyToModel()
    {
        if (!CanSave())
            return;

        _loading = true;
        _mouse.TrySetCpiDpi(ParseInt(_cpiDpi));
        _mouse.TrySetPollingIntervalMs(ParseInt(_pollingIntervalMs));
        _mouse.TrySetNativeSensorResolutionPpi(ParseInt(_nativeSensorResolutionPpi));
        _mouse.TrySetSensorResolutionPx(ParseInt(_sensorResolutionPx));
        _mouse.TrySetTemplateSizePx(ParseInt(_templateSizePx));
        _mouse.TrySetSearchIntervalPx(ParseInt(_searchIntervalPx));
        _mouse.TrySetMaxAccelerationG(ParseDouble(_maxAccelerationG));
        _mouse.TrySetSensorFps(ParseInt(_sensorFps));
        _loading = false;

        LoadDrafts();
        OnPropertyChanged(nameof(MaxSpeedIps));
    }

    private void LoadDrafts()
    {
        _loading = true;
        SetProperty(ref _cpiDpi, _mouse.CpiDpi.ToString(CultureInfo.CurrentCulture), nameof(CpiDpi));
        SetProperty(ref _pollingIntervalMs, _mouse.PollingIntervalMs.ToString(CultureInfo.CurrentCulture),
                    nameof(PollingIntervalMs));
        SetProperty(ref _nativeSensorResolutionPpi,
                    _mouse.NativeSensorResolutionPpi.ToString(CultureInfo.CurrentCulture),
                    nameof(NativeSensorResolutionPpi));
        SetProperty(ref _sensorResolutionPx, _mouse.SensorResolutionPx.ToString(CultureInfo.CurrentCulture),
                    nameof(SensorResolutionPx));
        SetProperty(ref _templateSizePx, _mouse.TemplateSizePx.ToString(CultureInfo.CurrentCulture),
                    nameof(TemplateSizePx));
        SetProperty(ref _searchIntervalPx, _mouse.SearchIntervalPx.ToString(CultureInfo.CurrentCulture),
                    nameof(SearchIntervalPx));
        SetProperty(ref _maxAccelerationG, _mouse.MaxAccelerationG.ToString(CultureInfo.CurrentCulture),
                    nameof(MaxAccelerationG));
        SetProperty(ref _sensorFps, _mouse.SensorFps.ToString(CultureInfo.CurrentCulture), nameof(SensorFps));
        _loading = false;

        RefreshState();
    }

    private void SetDraft(ref string field, string? value, string propertyName)
    {
        if (_loading)
            return;

        if (value is null)
        {
            OnPropertyChanged(propertyName);
            return;
        }

        if (!SetProperty(ref field, value, propertyName))
            return;

        RefreshState();
    }

    private void RefreshState()
    {
        SetProperty(ref _hasChanges, ComputeHasChanges(), nameof(HasChanges));
        OnPropertyChanged(nameof(IsValid));
        foreach (string propertyName in ErrorProperties)
            OnPropertyChanged(propertyName);

        SaveCommand.NotifyCanExecuteChanged();
        ResetCommand.NotifyCanExecuteChanged();
    }

    private bool ComputeHasChanges() =>
        IsIntDraftChanged(_cpiDpi, _mouse.CpiDpi, VirtualMouse.IsValidCpiDpi)
        || IsIntDraftChanged(_pollingIntervalMs, _mouse.PollingIntervalMs,
                             VirtualMouse.IsValidPollingIntervalMs)
        || IsIntDraftChanged(_nativeSensorResolutionPpi, _mouse.NativeSensorResolutionPpi,
                             VirtualMouse.IsValidNativeSensorResolutionPpi)
        || IsIntDraftChanged(_sensorResolutionPx, _mouse.SensorResolutionPx,
                             VirtualMouse.IsValidSensorResolutionPx)
        || IsIntDraftChanged(_templateSizePx, _mouse.TemplateSizePx, VirtualMouse.IsValidTemplateSizePx)
        || IsIntDraftChanged(_searchIntervalPx, _mouse.SearchIntervalPx,
                             VirtualMouse.IsValidSearchIntervalPx)
        || IsDoubleDraftChanged(_maxAccelerationG, _mouse.MaxAccelerationG,
                                VirtualMouse.IsValidMaxAccelerationG)
        || IsIntDraftChanged(_sensorFps, _mouse.SensorFps, VirtualMouse.IsValidSensorFps);

    private static bool IsIntDraftChanged(string text, int current, Func<int, bool> isValid) =>
        !TryValidateInt(text, isValid, out int value) || value != current;

    private static bool IsDoubleDraftChanged(string text, double current, Func<double, bool> isValid) =>
        !TryValidateDouble(text, isValid, out double value) || value != current;

    private static bool TryValidateInt(string? text, Func<int, bool> isValid, out int value) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value) && isValid(value);

    private static bool TryValidateDouble(string? text, Func<double, bool> isValid, out double value) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) && isValid(value);

    private static int ParseInt(string text) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value) ? value : 0;

    private static double ParseDouble(string text) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double value) ? value : 0d;

    private void Mouse_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_loading)
            return;

        if (HasChanges)
            RefreshState();
        else
            LoadDrafts();

        OnPropertyChanged(nameof(MaxSpeedIps));
    }
}
