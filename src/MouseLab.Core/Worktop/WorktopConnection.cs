using System;
using MouseLabAvaloniaDesktop.Models.Core;

namespace MouseLabAvaloniaDesktop.Models.Worktop
{
    public sealed class WorktopConnection
    {
        public WorktopConnection(Guid sourceId, Guid targetId)
        {
            SourceId = sourceId;
            TargetId = targetId;
        }

        public Guid SourceId { get; }

        public Guid TargetId { get; }

        public ConnectionKinds Kind { get; set; }

        public double Curvature { get; set; } = 0.5d;

        public bool HasManualControlPoints { get; set; }

        public PointD Control1 { get; set; }

        public PointD Control2 { get; set; }
    }
}
