namespace MouseLabAvaloniaDesktop.Models.DTO
{
    public class MovementSettingsDto
    {
        public double InitialSpeed { get; set; } = 10d;

        public double Acceleration { get; set; } = 0d;

        public int DelayMs { get; set; } = 0;

        public int WheelBeforeMovement { get; set; } = 0;
    }
}
