using System;
using MouseLabAvaloniaDesktop.Models.Worktop;

namespace MouseLabAvaloniaDesktop.Models.DTO
{
    public class ConnectionDto
    {
        public Guid SourceId { get; set; }

        public Guid TargetId { get; set; }

        public ConnectionKinds Kind { get; set; }

        public double Curvature { get; set; }

        public bool HasManualControlPoints { get; set; }

        public double Control1X { get; set; }

        public double Control1Y { get; set; }

        public double Control2X { get; set; }

        public double Control2Y { get; set; }
    }
}
