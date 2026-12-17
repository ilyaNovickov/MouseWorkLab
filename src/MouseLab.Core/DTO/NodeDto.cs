using System;

namespace MouseLabAvaloniaDesktop.Models.DTO
{
    public class NodeDto
    {
        public Guid Id { get; set; }

        public int X { get; set; }

        public int Y { get; set; }

        public string Label { get; set; } = string.Empty;

        public MovementPropertiesDto? MovementSettings { get; set; }
    }
}
