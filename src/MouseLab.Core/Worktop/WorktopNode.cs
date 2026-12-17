using System;

namespace MouseLabAvaloniaDesktop.Models.Worktop
{
    public sealed class WorktopNode
    {
        public WorktopNode(Guid id, int x, int y, string label)
        {
            Id = id;
            X = x;
            Y = y;
            Label = label;
        }

        public Guid Id { get; }

        public int X { get; set; }

        public int Y { get; set; }

        public string Label { get; set; }

        public MovementProperties MovementSettings { get; } = new();
    }
}
