using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_TAsk6
{
    using System;

    internal class Point3D : ICloneable
    {
        public int X, Y, Z;

        public Point3D(int x, int y, int z)
        {
            X = x; Y = y; Z = z;
        }

        public override string ToString()
        {
            return "Point Coordinates: (" + X + ", " + Y + ", " + Z + ")";
        }

        public static bool operator ==(Point3D a, Point3D b)
        {
            if (a is null || b is null) return false;
            return (a.X == b.X && a.Y == b.Y && a.Z == b.Z);
        }

        public static bool operator !=(Point3D a, Point3D b)
        {
            return !(a == b);
        }

        public object Clone()
        {
            return new Point3D(X, Y, Z);
        }

        public override bool Equals(object obj)
        {
            if (obj is Point3D p)
                return (X == p.X && Y == p.Y && Z == p.Z);
            return false;
        }

        public override int GetHashCode()
        {
            return X + Y + Z;
        }
    }
}
