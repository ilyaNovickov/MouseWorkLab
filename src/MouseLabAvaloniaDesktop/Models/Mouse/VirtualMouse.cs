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

    public const int MinCpiDpi = 100;
    public const int MaxCpiDpi = 32000;
    public const int MinPollingIntervalMs = 1;
    public const int MaxPollingIntervalMs = 1000;
    public const int MinNativeSensorResolutionPpi = 1;
    public const int MaxNativeSensorResolutionPpi = 100000;
    public const int MinSensorResolutionPx = 1;
    public const int MaxSensorResolutionPx = 10000;
    public const int MinTemplateSizePx = 1;
    public const int MaxTemplateSizePx = 10000;
    public const int MinSearchIntervalPx = 1;
    public const int MaxSearchIntervalPx = 10000;
    public const double MinAccelerationG = 0.1d;
    public const double MaxAllowedAccelerationG = 100d;
    public const int MinSensorFps = 1;
    public const int MaxSensorFps = 100000;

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

    public static bool IsValidCpiDpi(int value) => value >= MinCpiDpi && value <= MaxCpiDpi;

    public static bool IsValidPollingIntervalMs(int value) =>
        value >= MinPollingIntervalMs && value <= MaxPollingIntervalMs;

    public static bool IsValidNativeSensorResolutionPpi(int value) =>
        value >= MinNativeSensorResolutionPpi && value <= MaxNativeSensorResolutionPpi;

    public static bool IsValidSensorResolutionPx(int value) =>
        value >= MinSensorResolutionPx && value <= MaxSensorResolutionPx;

    public static bool IsValidTemplateSizePx(int value) =>
        value >= MinTemplateSizePx && value <= MaxTemplateSizePx;

    public static bool IsValidSearchIntervalPx(int value) =>
        value >= MinSearchIntervalPx && value <= MaxSearchIntervalPx;

    public static bool IsValidMaxAccelerationG(double value) =>
        double.IsFinite(value) && value >= MinAccelerationG && value <= MaxAllowedAccelerationG;

    public static bool IsValidSensorFps(int value) => value >= MinSensorFps && value <= MaxSensorFps;

    public bool TrySetCpiDpi(int value) =>
        TrySet(value, IsValidCpiDpi, ref _hasCpiDpiError, nameof(HasCpiDpiError), x => CpiDpi = x);

    public bool TrySetPollingIntervalMs(int value) =>
        TrySet(value, IsValidPollingIntervalMs, ref _hasPollingIntervalMsError,
               nameof(HasPollingIntervalMsError), x => PollingIntervalMs = x);

    public bool TrySetNativeSensorResolutionPpi(int value) =>
        TrySet(value, IsValidNativeSensorResolutionPpi,
               ref _hasNativeSensorResolutionPpiError, nameof(HasNativeSensorResolutionPpiError),
               x =>
               {
                   NativeSensorResolutionPpi = x;
                   OnPropertyChanged(nameof(MaxSpeedIps));
               });

    public bool TrySetSensorResolutionPx(int value) =>
        TrySet(value, IsValidSensorResolutionPx, ref _hasSensorResolutionPxError,
               nameof(HasSensorResolutionPxError), x => SensorResolutionPx = x);

    public bool TrySetTemplateSizePx(int value) =>
        TrySet(value, IsValidTemplateSizePx, ref _hasTemplateSizePxError,
               nameof(HasTemplateSizePxError), x => TemplateSizePx = x);

    public bool TrySetSearchIntervalPx(int value) =>
        TrySet(value, IsValidSearchIntervalPx, ref _hasSearchIntervalPxError,
               nameof(HasSearchIntervalPxError), x =>
               {
                   SearchIntervalPx = x;
                   OnPropertyChanged(nameof(MaxSpeedIps));
               });

    public bool TrySetMaxAccelerationG(double value) =>
        TrySet(value, IsValidMaxAccelerationG, ref _hasMaxAccelerationGError,
               nameof(HasMaxAccelerationGError), x => MaxAccelerationG = x);

    public bool TrySetSensorFps(int value) =>
        TrySet(value, IsValidSensorFps, ref _hasSensorFpsError,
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

    private bool TrySet(int value, Func<int, bool> isValid, ref bool hasError,
                        string errorProperty, Action<int> assign)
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

    private bool TrySet(double value, Func<double, bool> isValid, ref bool hasError,
                        string errorProperty, Action<double> assign)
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
