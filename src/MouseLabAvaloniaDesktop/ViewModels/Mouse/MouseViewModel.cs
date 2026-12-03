using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using MouseLabAvaloniaDesktop.Models.DTO;
using MouseLabAvaloniaDesktop.Models.Mouse;
using MouseLabAvaloniaDesktop.Services.Implementations;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels.Mouse;

public sealed class MouseViewModel : TranslatedViewModelBase, ISettingsSectionViewModel
{
    private readonly VirtualMouse _mouse;
    private MouseDto _savedState;

    private int _cpiDpi;
    private int _pollingIntervalMs;
    private int _nativeSensorResolutionPpi;
    private int _sensorResolutionPx;
    private int _templateSizePx;
    private int _searchIntervalPx;
    private double _maxAccelerationG;
    private int _sensorFps;

    public MouseViewModel(ITranslationService translation, ModelingEnv modelingEnv)
        : base(translation)
    {
        _mouse = modelingEnv.Mouse;
        _savedState = _mouse.ToDto();
        _mouse.PropertyChanged += Mouse_PropertyChanged;
        SyncFromModel();
    }

    public int CpiDpi
    {
        get => _cpiDpi;
        set => TrySet(value, _mouse.TrySetCpiDpi, nameof(CpiDpi), ref _cpiDpi);
    }

    public int PollingIntervalMs
    {
        get => _pollingIntervalMs;
        set => TrySet(value, _mouse.TrySetPollingIntervalMs, nameof(PollingIntervalMs), ref _pollingIntervalMs);
    }

    public int NativeSensorResolutionPpi
    {
        get => _nativeSensorResolutionPpi;
        set => TrySet(value, _mouse.TrySetNativeSensorResolutionPpi,
                      nameof(NativeSensorResolutionPpi), ref _nativeSensorResolutionPpi);
    }

    public int SensorResolutionPx
    {
        get => _sensorResolutionPx;
        set => TrySet(value, _mouse.TrySetSensorResolutionPx, nameof(SensorResolutionPx), ref _sensorResolutionPx);
    }

    public int TemplateSizePx
    {
        get => _templateSizePx;
        set => TrySet(value, _mouse.TrySetTemplateSizePx, nameof(TemplateSizePx), ref _templateSizePx);
    }

    public int SearchIntervalPx
    {
        get => _searchIntervalPx;
        set => TrySet(value, _mouse.TrySetSearchIntervalPx, nameof(SearchIntervalPx), ref _searchIntervalPx);
    }

    public double MaxAccelerationG
    {
        get => _maxAccelerationG;
        set => TrySet(value, _mouse.TrySetMaxAccelerationG, nameof(MaxAccelerationG), ref _maxAccelerationG);
    }

    public int SensorFps
    {
        get => _sensorFps;
        set => TrySet(value, _mouse.TrySetSensorFps, nameof(SensorFps), ref _sensorFps);
    }

    public double MaxSpeedIps => _mouse.MaxSpeedIps;

    public bool IsValid => _mouse.IsValid;

    public bool HasCpiDpiError => _mouse.HasCpiDpiError;

    public bool HasPollingIntervalMsError => _mouse.HasPollingIntervalMsError;

    public bool HasNativeSensorResolutionPpiError => _mouse.HasNativeSensorResolutionPpiError;

    public bool HasSensorResolutionPxError => _mouse.HasSensorResolutionPxError;

    public bool HasTemplateSizePxError => _mouse.HasTemplateSizePxError;

    public bool HasSearchIntervalPxError => _mouse.HasSearchIntervalPxError;

    public bool HasMaxAccelerationGError => _mouse.HasMaxAccelerationGError;

    public bool HasSensorFpsError => _mouse.HasSensorFpsError;

    public void Save() => _savedState = _mouse.ToDto();

    public void Reset() => _mouse.LoadDto(_savedState);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _mouse.PropertyChanged -= Mouse_PropertyChanged;

        base.Dispose(disposing);
    }

    private void TrySet<T>(T value, Func<T, bool> trySetModel, string propertyName, ref T field)
    {
        if (EqualityComparer<T>.Default.Equals(value, field))
            return;

        if (trySetModel(value))
            SetProperty(ref field, value);
        else
            OnPropertyChanged(propertyName);
    }

    private void Mouse_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(VirtualMouse.CpiDpi):
                SetProperty(ref _cpiDpi, _mouse.CpiDpi, nameof(CpiDpi));
                break;
            case nameof(VirtualMouse.PollingIntervalMs):
                SetProperty(ref _pollingIntervalMs, _mouse.PollingIntervalMs, nameof(PollingIntervalMs));
                break;
            case nameof(VirtualMouse.NativeSensorResolutionPpi):
                SetProperty(ref _nativeSensorResolutionPpi, _mouse.NativeSensorResolutionPpi,
                            nameof(NativeSensorResolutionPpi));
                break;
            case nameof(VirtualMouse.SensorResolutionPx):
                SetProperty(ref _sensorResolutionPx, _mouse.SensorResolutionPx, nameof(SensorResolutionPx));
                break;
            case nameof(VirtualMouse.TemplateSizePx):
                SetProperty(ref _templateSizePx, _mouse.TemplateSizePx, nameof(TemplateSizePx));
                break;
            case nameof(VirtualMouse.SearchIntervalPx):
                SetProperty(ref _searchIntervalPx, _mouse.SearchIntervalPx, nameof(SearchIntervalPx));
                break;
            case nameof(VirtualMouse.MaxAccelerationG):
                SetProperty(ref _maxAccelerationG, _mouse.MaxAccelerationG, nameof(MaxAccelerationG));
                break;
            case nameof(VirtualMouse.SensorFps):
                SetProperty(ref _sensorFps, _mouse.SensorFps, nameof(SensorFps));
                break;
            case nameof(VirtualMouse.MaxSpeedIps):
                OnPropertyChanged(nameof(MaxSpeedIps));
                break;
            case nameof(VirtualMouse.IsValid):
                OnPropertyChanged(nameof(IsValid));
                break;
            case nameof(VirtualMouse.HasCpiDpiError):
                OnPropertyChanged(nameof(HasCpiDpiError));
                break;
            case nameof(VirtualMouse.HasPollingIntervalMsError):
                OnPropertyChanged(nameof(HasPollingIntervalMsError));
                break;
            case nameof(VirtualMouse.HasNativeSensorResolutionPpiError):
                OnPropertyChanged(nameof(HasNativeSensorResolutionPpiError));
                break;
            case nameof(VirtualMouse.HasSensorResolutionPxError):
                OnPropertyChanged(nameof(HasSensorResolutionPxError));
                break;
            case nameof(VirtualMouse.HasTemplateSizePxError):
                OnPropertyChanged(nameof(HasTemplateSizePxError));
                break;
            case nameof(VirtualMouse.HasSearchIntervalPxError):
                OnPropertyChanged(nameof(HasSearchIntervalPxError));
                break;
            case nameof(VirtualMouse.HasMaxAccelerationGError):
                OnPropertyChanged(nameof(HasMaxAccelerationGError));
                break;
            case nameof(VirtualMouse.HasSensorFpsError):
                OnPropertyChanged(nameof(HasSensorFpsError));
                break;
        }
    }

    private void SyncFromModel()
    {
        SetProperty(ref _cpiDpi, _mouse.CpiDpi, nameof(CpiDpi));
        SetProperty(ref _pollingIntervalMs, _mouse.PollingIntervalMs, nameof(PollingIntervalMs));
        SetProperty(ref _nativeSensorResolutionPpi, _mouse.NativeSensorResolutionPpi,
                    nameof(NativeSensorResolutionPpi));
        SetProperty(ref _sensorResolutionPx, _mouse.SensorResolutionPx, nameof(SensorResolutionPx));
        SetProperty(ref _templateSizePx, _mouse.TemplateSizePx, nameof(TemplateSizePx));
        SetProperty(ref _searchIntervalPx, _mouse.SearchIntervalPx, nameof(SearchIntervalPx));
        SetProperty(ref _maxAccelerationG, _mouse.MaxAccelerationG, nameof(MaxAccelerationG));
        SetProperty(ref _sensorFps, _mouse.SensorFps, nameof(SensorFps));
    }
}
