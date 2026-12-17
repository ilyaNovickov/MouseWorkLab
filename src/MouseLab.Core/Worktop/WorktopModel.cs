using System;
using System.Collections.Generic;
using System.Linq;
using MouseLabAvaloniaDesktop.Models.Core;

namespace MouseLabAvaloniaDesktop.Models.Worktop
{
    public sealed class WorktopModel
    {
        public const int MaxNodes = 1024;

        private readonly List<WorktopNode> _nodes = new();
        private readonly List<WorktopConnection> _connections = new();

        public IReadOnlyList<WorktopNode> Nodes => _nodes;

        public IReadOnlyList<WorktopConnection> Connections => _connections;

        public WorktopNode AddNode(int x, int y, string label)
        {
            if (_nodes.Count >= MaxNodes)
                throw new InvalidOperationException("Node limit reached");

            var node = new WorktopNode(Guid.NewGuid(), x, y, label);
            _nodes.Add(node);
            return node;
        }

        public WorktopNode? FindNode(Guid id) =>
            _nodes.FirstOrDefault(node => node.Id == id);

        public void MoveNode(Guid id, int x, int y)
        {
            WorktopNode? node = FindNode(id);
            if (node is null)
                return;

            node.X = x;
            node.Y = y;
        }

        public WorktopConnection? Connect(Guid sourceId, Guid targetId)
        {
            if (sourceId == targetId || FindNode(sourceId) is null || FindNode(targetId) is null)
                return null;

            if (FindConnection(sourceId) is not null || FindIncoming(targetId) is not null)
                return null;

            var connection = new WorktopConnection(sourceId, targetId);
            _connections.Add(connection);
            return connection;
        }

        public WorktopConnection? FindConnection(Guid sourceId) =>
            _connections.FirstOrDefault(c => c.SourceId == sourceId);

        public double GetFinalSpeed(Guid nodeId, double pixelsPerInch)
        {
            WorktopNode? node = FindNode(nodeId);
            if (node is null)
                return 0d;

            return ComputeFinalSpeed(node.MovementSettings, GetPathLengthInches(node, pixelsPerInch));
        }

        public double GetEstimatedMovementTimeMs(Guid nodeId, double pixelsPerInch)
        {
            WorktopNode? node = FindNode(nodeId);
            if (node is null)
                return 0d;

            double distanceInches = GetPathLengthInches(node, pixelsPerInch);
            double denominator = ComputeFinalSpeed(node.MovementSettings, distanceInches)
                + node.MovementSettings.InitialSpeed;

            return denominator > 0d ? 2d * distanceInches / denominator * 1000d : 0d;
        }

        public bool IsActionListTruncated(Guid nodeId, double pixelsPerInch)
        {
            WorktopNode? node = FindNode(nodeId);
            if (node is null)
                return false;

            return node.MovementSettings.GetTotalActionsTimeMs()
                > GetEstimatedMovementTimeMs(nodeId, pixelsPerInch);
        }

        private static double ComputeFinalSpeed(MovementProperties settings, double distanceInches)
        {
            double initialSpeed = settings.InitialSpeed;
            return Math.Sqrt(Math.Max(0d, initialSpeed * initialSpeed
                + 2d * settings.Acceleration * distanceInches));
        }

        private double GetPathLengthInches(WorktopNode node, double pixelsPerInch)
        {
            double distancePixels = 0d;
            WorktopConnection? link = FindConnection(node.Id);
            if (link is not null && FindNode(link.TargetId) is { } target)
            {
                ConnectionPath path = ConnectionGeometry.Build(
                    new PointD(node.X, node.Y), new PointD(target.X, target.Y),
                    link.Kind, link.Curvature);

                if (link.Kind == ConnectionKinds.Curved && link.HasManualControlPoints)
                    path = path with { Control1 = link.Control1, Control2 = link.Control2 };

                distancePixels = ConnectionGeometry.GetLength(path, link.Kind);
            }

            return pixelsPerInch > 0d ? distancePixels / pixelsPerInch : 0d;
        }

        public WorktopConnection? FindIncoming(Guid targetId) =>
            _connections.FirstOrDefault(c => c.TargetId == targetId);

        public WorktopConnection? FindConnection(Guid sourceId, Guid targetId) =>
            _connections.FirstOrDefault(c => c.SourceId == sourceId && c.TargetId == targetId);

        public void SetConnectionKind(Guid sourceId, ConnectionKinds kind)
        {
            WorktopConnection? connection = FindConnection(sourceId);
            if (connection is not null)
                connection.Kind = kind;
        }

        public void SetControlPoint(Guid sourceId, int index, PointD point)
        {
            WorktopConnection? connection = FindConnection(sourceId);
            if (connection is null)
                return;

            if (index == 0)
                connection.Control1 = point;
            else if (index == 1)
                connection.Control2 = point;
            else
                return;

            connection.HasManualControlPoints = true;
        }

        public void RemoveNode(Guid id)
        {
            WorktopNode? node = FindNode(id);
            if (node is null)
                return;

            WorktopConnection? incoming = FindIncoming(id);
            WorktopConnection? outgoing = FindConnection(id);

            if (incoming is not null)
                _connections.Remove(incoming);

            if (outgoing is not null)
                _connections.Remove(outgoing);

            _nodes.Remove(node);

            if (incoming is not null && outgoing is not null)
                Connect(incoming.SourceId, outgoing.TargetId);

            Renumber();
        }

        public IReadOnlyList<WorktopNode> GetOrderedNodes()
        {
            var result = new List<WorktopNode>(_nodes.Count);
            if (_nodes.Count == 0)
                return result;

            WorktopNode? current = _nodes.FirstOrDefault(node => FindIncoming(node.Id) is null);
            var visited = new HashSet<Guid>();

            while (current is not null && visited.Add(current.Id))
            {
                result.Add(current);
                current = FindConnection(current.Id) is { } link ? FindNode(link.TargetId) : null;
            }

            foreach (WorktopNode node in _nodes)
            {
                if (!visited.Contains(node.Id))
                    result.Add(node);
            }

            return result;
        }

        public void Clear()
        {
            _nodes.Clear();
            _connections.Clear();
        }

        public WorktopNode RestoreNode(WorktopNode node)
        {
            _nodes.Add(node);
            return node;
        }

        public WorktopConnection RestoreConnection(WorktopConnection connection)
        {
            _connections.Add(connection);
            return connection;
        }

        private void Renumber()
        {
            IReadOnlyList<WorktopNode> ordered = GetOrderedNodes();
            for (int i = 0; i < ordered.Count; i++)
                ordered[i].Label = i.ToString();
        }
    }
}
