using MouseLabAvaloniaDesktop.Models.Worktop;

namespace MouseLabAvaloniaDesktop.Models.DTO
{
    public class ButtonEventActionDto
    {
        public Buttons Button { get; set; } = Buttons.None;

        public ButtonActions ButtonAction { get; set; } = ButtonActions.Release;

        public double TimeMs { get; set; } = 0d;

        public int Wheel { get; set; } = 0;

        public double WheelSpeedUnitsPerSecond { get; set; } = 0d;
    }
}
