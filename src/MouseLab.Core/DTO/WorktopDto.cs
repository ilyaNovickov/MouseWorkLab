using System.Collections.Generic;

namespace MouseLabAvaloniaDesktop.Models.DTO
{
    public class WorktopDto
    {
        public int Resolution { get; set; }

        public int? Seed { get; set; }

        public List<NodeDto> Nodes { get; set; } = new();

        public List<ConnectionDto> Connections { get; set; } = new();
    }
}
