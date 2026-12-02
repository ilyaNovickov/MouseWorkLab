namespace MouseLabAvaloniaDesktop.Models.DTO;

public class MouseDto
{
    public int CpiDpi { get; set; } = 800;

    public int PollingIntervalMs { get; set; } = 8;

    public int NativeSensorResolutionPpi { get; set; } = 500;

    public int SensorResolutionPx { get; set; } = 30;

    public double MaxSpeedIps { get; set; } = 100d;

    public double MaxAccelerationG { get; set; } = 10d;

    public int SensorFps { get; set; } = 6000;
}
