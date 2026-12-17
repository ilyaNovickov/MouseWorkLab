using System;
using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.Core;

namespace MouseLabAvaloniaDesktop.Models.Worktop
{
    public readonly record struct ConnectionPath(
        PointD Start, PointD End, PointD Control1, PointD Control2);

    public static class ConnectionGeometry
    {
        public const double NodeRadius = 4d;
        public const double ConnectorOverlap = 1d;

        public static ConnectionPath Build(
            PointD sourceCenter, PointD targetCenter, ConnectionKinds kind, double curvature)
        {
            double dx = targetCenter.X - sourceCenter.X;
            double dy = targetCenter.Y - sourceCenter.Y;
            double length = Math.Sqrt(dx * dx + dy * dy);
            double ux = length > 0d ? dx / length : 1d;
            double uy = length > 0d ? dy / length : 0d;

            if (length < NodeRadius * 2d)
                return new ConnectionPath(sourceCenter, targetCenter, sourceCenter, targetCenter);

            double connectorRadius = NodeRadius - ConnectorOverlap;
            var start = new PointD(sourceCenter.X + ux * connectorRadius,
                                   sourceCenter.Y + uy * connectorRadius);
            var end = new PointD(targetCenter.X - ux * connectorRadius,
                                 targetCenter.Y - uy * connectorRadius);

            if (kind == ConnectionKinds.Straight)
                return new ConnectionPath(start, end, start, end);

            double nx = -uy;
            double ny = ux;
            double offset = length * curvature;
            var control1 = new PointD(start.X + dx * 0.4 + nx * offset * 0.25,
                                      start.Y + dy * 0.4 + ny * offset * 0.25);
            var control2 = new PointD(end.X + dx * -0.4 + nx * offset * 0.25,
                                      end.Y + dy * -0.4 + ny * offset * 0.25);
            return new ConnectionPath(start, end, control1, control2);
        }

        public static double GetLength(ConnectionPath path, ConnectionKinds kind)
        {
            if (kind == ConnectionKinds.Straight)
                return Distance(path.Start, path.End);

            const int steps = 32;
            double length = 0d;
            PointD previous = path.Start;
            for (int i = 1; i <= steps; i++)
            {
                PointD current = BezierPoint(path.Start, path.Control1, path.Control2,
                                             path.End, i / (double)steps);
                length += Distance(previous, current);
                previous = current;
            }

            return length;
        }

        public static PointD BezierPoint(PointD p0, PointD p1, PointD p2, PointD p3, double t)
        {
            double u = 1d - t;
            double a = u * u * u;
            double b = 3d * u * u * t;
            double c = 3d * u * t * t;
            double d = t * t * t;

            return new PointD(
                p0.X * a + p1.X * b + p2.X * c + p3.X * d,
                p0.Y * a + p1.Y * b + p2.Y * c + p3.Y * d);
        }

        public static PointD BezierTangent(PointD p0, PointD p1, PointD p2, PointD p3, double t)
        {
            double u = 1d - t;
            double a = 3d * u * u;
            double b = 6d * u * t;
            double c = 3d * t * t;

            return new PointD(
                (p1.X - p0.X) * a + (p2.X - p1.X) * b + (p3.X - p2.X) * c,
                (p1.Y - p0.Y) * a + (p2.Y - p1.Y) * b + (p3.Y - p2.Y) * c);
        }

        private static double Distance(PointD first, PointD second)
        {
            double dx = second.X - first.X;
            double dy = second.Y - first.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
