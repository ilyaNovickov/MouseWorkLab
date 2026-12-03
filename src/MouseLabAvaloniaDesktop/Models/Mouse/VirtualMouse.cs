using System;
using CommunityToolkit.Mvvm.ComponentModel;
using MouseLabAvaloniaDesktop.Models.DTO;

namespace MouseLabAvaloniaDesktop.Models.Mouse;

public sealed class VirtualMouse : ObservableObject, IDataTransferObject<MouseDto>
{
    public const int DefaultCpiDpi = 800;
    public const int DefaultPollingIntervalMs = 8;
    public const int DefaultNativeSensorResolutionPpi = 500;
    public const int DefaultSensorResolutionPx = 30;
    public const int DefaultTemplateSizePx = 30;
    public const int DefaultSearchIntervalPx = 16;
    public const double DefaultMaxAccelerationG = 10d;
    public const int DefaultSensorFps = 6000;

    private const int MinCpiDpi = 100;
    private const int MaxCpiDpi = 32000;
    private const int MinPollingIntervalMs = 1;
    private const int MaxPollingIntervalMs = 1000;
    private const int MinNativeSensorResolutionPpi = 1;
    private const int MaxNativeSensorResolutionPpi = 100000;
    private const int MinSensorResolutionPx = 1;
    private const int MaxSensorResolutionPx = 10000;
    private const int MinTemplateSizePx = 1;
    private const int MaxTemplateSizePx = 10000;
    private const int MinSearchIntervalPx = 1;
    private const int MaxSearchIntervalPx = 10000;
    private const double MaxAllowedAccelerationG = 100d;
    private const int MinSensorFps = 1;
    private const int MaxSensorFps = 100000;

    private int _cpiDpi = DefaultCpiDpi;
    private int _pollingIntervalMs = DefaultPollingIntervalMs;
    private int _nativeSensorResolutionPpi = DefaultNativeSensorResolutionPpi;
    private int _sensorResolutionPx = DefaultSensorResolutionPx;
    private int _templateSizePx = DefaultTemplateSizePx;
    private int _searchIntervalPx = DefaultSearchIntervalPx;
    private double _maxAccelerationG = DefaultMaxAccelerationG;
    private int _sensorFps = DefaultSensorFps;

    private bool _hasCpiDpiError;
    private bool _hasPollingIntervalMsError;
    private bool _hasNativeSensorResolutionPpiError;
    private bool _hasSensorResolutionPxError;
    private bool _hasTemplateSizePxError;
    private bool _hasSearchIntervalPxError;
    private bool _hasMaxAccelerationGError;
    private bool _hasSensorFpsError;

    public int CpiDpi
    {
        get => _cpiDpi;
        private set => SetProperty(ref _cpiDpi, value);
    }

    public int PollingIntervalMs
    {
        get => _pollingIntervalMs;
        private set => SetProperty(ref _pollingIntervalMs, value);
    }

    public int NativeSensorResolutionPpi
    {
        get => _nativeSensorResolutionPpi;
        private set => SetProperty(ref _nativeSensorResolutionPpi, value);
    }

    public int SensorResolutionPx
    {
        get => _sensorResolutionPx;
        private set => SetProperty(ref _sensorResolutionPx, value);
    }

    public int TemplateSizePx
    {
        get => _templateSizePx;
        private set => SetProperty(ref _templateSizePx, value);
    }

    public int SearchIntervalPx
    {
        get => _searchIntervalPx;
        private set => SetProperty(ref _searchIntervalPx, value);
    }

    public double MaxSpeedIps =>
        (double)SearchIntervalPx / NativeSensorResolutionPpi * SensorFps;

    public double MaxAccelerationG
    {
        get => _maxAccelerationG;
        private set => SetProperty(ref _maxAccelerationG, value);
    }

    public int SensorFps
    {
        get => _sensorFps;
        private set => SetProperty(ref _sensorFps, value);
    }

    public bool HasCpiDpiError => _hasCpiDpiError;

    public bool HasPollingIntervalMsError => _hasPollingIntervalMsError;

    public bool HasNativeSensorResolutionPpiError => _hasNativeSensorResolutionPpiError;

    public bool HasSensorResolutionPxError => _hasSensorResolutionPxError;

    public bool HasTemplateSizePxError => _hasTemplateSizePxError;

    public bool HasSearchIntervalPxError => _hasSearchIntervalPxError;

    public bool HasMaxAccelerationGError => _hasMaxAccelerationGError;

    public bool HasSensorFpsError => _hasSensorFpsError;

    public bool IsValid => !HasCpiDpiError && !HasPollingIntervalMsError
        && !HasNativeSensorResolutionPpiError && !HasSensorResolutionPxError
        && !HasTemplateSizePxError && !HasSearchIntervalPxError
        && !HasMaxAccelerationGError && !HasSensorFpsError;

    public bool TrySetCpiDpi(int value) =>
        TrySet(value, MinCpiDpi, MaxCpiDpi, ref _hasCpiDpiError,
               nameof(HasCpiDpiError), x => CpiDpi = x);

    public bool TrySetPollingIntervalMs(int value) =>
        TrySet(value, MinPollingIntervalMs, MaxPollingIntervalMs, ref _hasPollingIntervalMsError,
               nameof(HasPollingIntervalMsError), x => PollingIntervalMs = x);

    public bool TrySetNativeSensorResolutionPpi(int value) =>
        TrySet(value, MinNativeSensorResolutionPpi, MaxNativeSensorResolutionPpi,
               ref _hasNativeSensorResolutionPpiError, nameof(HasNativeSensorResolutionPpiError),
               x =>
               {
                   NativeSensorResolutionPpi = x;
                   OnPropertyChanged(nameof(MaxSpeedIps));
               });

    public bool TrySetSensorResolutionPx(int value) =>
        TrySet(value, MinSensorResolutionPx, MaxSensorResolutionPx, ref _hasSensorResolutionPxError,
               nameof(HasSensorResolutionPxError), x => SensorResolutionPx = x);

    public bool TrySetTemplateSizePx(int value) =>
        TrySet(value, MinTemplateSizePx, MaxTemplateSizePx, ref _hasTemplateSizePxError,
               nameof(HasTemplateSizePxError), x => TemplateSizePx = x);

    public bool TrySetSearchIntervalPx(int value) =>
        TrySet(value, MinSearchIntervalPx, MaxSearchIntervalPx, ref _hasSearchIntervalPxError,
               nameof(HasSearchIntervalPxError), x =>
               {
                   SearchIntervalPx = x;
                   OnPropertyChanged(nameof(MaxSpeedIps));
               });

    public bool TrySetMaxAccelerationG(double value) =>
        TrySet(value, MaxAllowedAccelerationG, ref _hasMaxAccelerationGError,
               nameof(HasMaxAccelerationGError), x => MaxAccelerationG = x);

    public bool TrySetSensorFps(int value) =>
        TrySet(value, MinSensorFps, MaxSensorFps, ref _hasSensorFpsError,
               nameof(HasSensorFpsError), x =>
               {
                   SensorFps = x;
                   OnPropertyChanged(nameof(MaxSpeedIps));
               });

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

    private bool TrySet(int value, int min, int max, ref bool hasError,
                        string errorProperty, Action<int> assign)
    {
        if (value < min || value > max)
        {
            SetError(ref hasError, errorProperty, true);
            return false;
        }

        assign(value);
        SetError(ref hasError, errorProperty, false);
        return true;
    }

    private bool TrySet(double value, double max, ref bool hasError,
                        string errorProperty, Action<double> assign)
    {
        if (!double.IsFinite(value) || value <= 0d || value > max)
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
