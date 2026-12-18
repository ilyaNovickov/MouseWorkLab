using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace MouseLabAvaloniaDesktop.Models.Core
{
    public struct PointD
    {
        public PointD() : this(0, 0)
        {

        }

        public PointD(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; init; }
        public double Y { get; init; }

        public bool Equals(PointD point)
        {
            return this.X == point.X && this.Y == point.Y;
        }

        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            if (obj is not PointD point)
                throw new Exception("The compared object is not point");

            return this.Equals(point);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public static PointD operator +(PointD a, PointD b)
        {
            return new PointD(a.X + b.X, a.Y + b.Y);
        }

        public static PointD operator +(PointD a, Vector b)
        {
            return new PointD(a.X + b.Dx, a.Y + b.Dy);
        }

        public static PointD operator -(PointD a, PointD b)
        {
            return new PointD(a.X - b.X, a.Y - b.Y);
        }

        public static PointD operator -(PointD a, Vector b)
        {
            return new PointD(a.X - b.Dx, a.Y - b.Dy);
        }

        public static PointD operator -(PointD a)
        {
            return new PointD(-a.X, -a.Y);
        }

        public static PointD operator *(PointD a, int x)
        {
            return new PointD(a.X * x, a.Y * x);
        }

        public static PointD operator /(PointD a, int x)
        {
            return new PointD(a.X / x, a.Y / x);
        }

        public static bool operator ==(PointD a, PointD b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(PointD a, PointD b)
        {
            return a.Equals(b);
        }
    }
}
