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
    public const double DefaultMaxSpeedIps = 100d;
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
    private const double MaxAllowedSpeedIps = 1000d;
    private const double MaxAllowedAccelerationG = 100d;
    private const int MinSensorFps = 1;
    private const int MaxSensorFps = 100000;

    private int _cpiDpi = DefaultCpiDpi;
    private int _pollingIntervalMs = DefaultPollingIntervalMs;
    private int _nativeSensorResolutionPpi = DefaultNativeSensorResolutionPpi;
    private int _sensorResolutionPx = DefaultSensorResolutionPx;
    private double _maxSpeedIps = DefaultMaxSpeedIps;
    private double _maxAccelerationG = DefaultMaxAccelerationG;
    private int _sensorFps = DefaultSensorFps;

    private bool _hasCpiDpiError;
    private bool _hasPollingIntervalMsError;
    private bool _hasNativeSensorResolutionPpiError;
    private bool _hasSensorResolutionPxError;
    private bool _hasMaxSpeedIpsError;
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

    public double MaxSpeedIps
    {
        get => _maxSpeedIps;
        private set => SetProperty(ref _maxSpeedIps, value);
    }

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

    public bool HasMaxSpeedIpsError => _hasMaxSpeedIpsError;

    public bool HasMaxAccelerationGError => _hasMaxAccelerationGError;

    public bool HasSensorFpsError => _hasSensorFpsError;

    public bool IsValid => !HasCpiDpiError && !HasPollingIntervalMsError
        && !HasNativeSensorResolutionPpiError && !HasSensorResolutionPxError
        && !HasMaxSpeedIpsError && !HasMaxAccelerationGError && !HasSensorFpsError;

    public bool TrySetCpiDpi(int value) =>
        TrySet(value, MinCpiDpi, MaxCpiDpi, ref _hasCpiDpiError,
               nameof(HasCpiDpiError), x => CpiDpi = x);

    public bool TrySetPollingIntervalMs(int value) =>
        TrySet(value, MinPollingIntervalMs, MaxPollingIntervalMs, ref _hasPollingIntervalMsError,
               nameof(HasPollingIntervalMsError), x => PollingIntervalMs = x);

    public bool TrySetNativeSensorResolutionPpi(int value) =>
        TrySet(value, MinNativeSensorResolutionPpi, MaxNativeSensorResolutionPpi,
               ref _hasNativeSensorResolutionPpiError, nameof(HasNativeSensorResolutionPpiError),
               x => NativeSensorResolutionPpi = x);

    public bool TrySetSensorResolutionPx(int value) =>
        TrySet(value, MinSensorResolutionPx, MaxSensorResolutionPx, ref _hasSensorResolutionPxError,
               nameof(HasSensorResolutionPxError), x => SensorResolutionPx = x);

    public bool TrySetMaxSpeedIps(double value) =>
        TrySet(value, MaxAllowedSpeedIps, ref _hasMaxSpeedIpsError,
               nameof(HasMaxSpeedIpsError), x => MaxSpeedIps = x);

    public bool TrySetMaxAccelerationG(double value) =>
        TrySet(value, MaxAllowedAccelerationG, ref _hasMaxAccelerationGError,
               nameof(HasMaxAccelerationGError), x => MaxAccelerationG = x);

    public bool TrySetSensorFps(int value) =>
        TrySet(value, MinSensorFps, MaxSensorFps, ref _hasSensorFpsError,
               nameof(HasSensorFpsError), x => SensorFps = x);

    public MouseDto ToDto() => new()
    {
        CpiDpi = CpiDpi,
        PollingIntervalMs = PollingIntervalMs,
        NativeSensorResolutionPpi = NativeSensorResolutionPpi,
        SensorResolutionPx = SensorResolutionPx,
        MaxSpeedIps = MaxSpeedIps,
        MaxAccelerationG = MaxAccelerationG,
        SensorFps = SensorFps
    };

    public void LoadDto(MouseDto value)
    {
        TrySetCpiDpi(value.CpiDpi);
        TrySetPollingIntervalMs(value.PollingIntervalMs);
        TrySetNativeSensorResolutionPpi(value.NativeSensorResolutionPpi);
        TrySetSensorResolutionPx(value.SensorResolutionPx);
        TrySetMaxSpeedIps(value.MaxSpeedIps);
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
