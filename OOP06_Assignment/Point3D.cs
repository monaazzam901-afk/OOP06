using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP06_Assignment
{
        public class Point3D : ICloneable, IComparable<Point3D>
        {
            public double X { get; set; }
            public double Y { get; set; }
            public double Z { get; set; }

            // -------- Constructors with Chaining --------
            public Point3D() : this(0, 0, 0) { }

            public Point3D(double x, double y) : this(x, y, 0) { }

            public Point3D(double x, double y, double z)
            {
                X = x;
                Y = y;
                Z = z;
            }

            // -------- Override ToString --------
            public override string ToString()
            {
                return $"Point Coordinates: ({X}, {Y}, {Z})";
            }

            // -------- Operator Overloading for == and != --------
            public static bool operator ==(Point3D p1, Point3D p2)
            {
                if (ReferenceEquals(p1, p2))
                    return true;
                if (p1 is null || p2 is null)
                    return false;
                return p1.X == p2.X && p1.Y == p2.Y && p1.Z == p2.Z;
            }

            public static bool operator !=(Point3D p1, Point3D p2)
            {
                return !(p1 == p2);
            }

            public override bool Equals(object? obj)
            {
                if (obj is Point3D other)
                    return this == other;
                return false;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(X, Y, Z);
            }

            // -------- Implement ICloneable --------
            public object Clone()
            {
                return new Point3D(X, Y, Z);
            }

            // -------- Implement IComparable (for sorting) --------
            public int CompareTo(Point3D? other)
            {
                if (other == null) return 1;
                if (X != other.X) return X.CompareTo(other.X);
                return Y.CompareTo(other.Y);
            }
        }
    }


