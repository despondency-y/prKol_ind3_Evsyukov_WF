using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind3_Evsyukov_WF
{
    public class Vector3D
    {
        public double[] Coords { get; }

        public Vector3D(double x, double y, double z)
        {
            Coords = new double[] { x, y, z };
        }

        public Vector3D Add(Vector3D other)
        {
            var res = Coords.Zip(other.Coords, (a, b) => a + b).ToArray();
            return new Vector3D(res[0], res[1], res[2]);
        }

        public Vector3D Sub(Vector3D other)
        {
            var res = Coords.Zip(other.Coords, (a, b) => a - b).ToArray();
            return new Vector3D(res[0], res[1], res[2]);
        }

        public double DotProduct(Vector3D other)
        {
            return Coords.Zip(other.Coords, (a, b) => a * b).Sum();
        }

        public double Length()
        {
            return Math.Sqrt(Coords.Select(c => c * c).Sum());
        }

        public double Cosine(Vector3D other)
        {
            double lenProduct = this.Length() * other.Length();
            if (lenProduct == 0) return 0;
            return DotProduct(other) / lenProduct;
        }

        public override string ToString() => $"({Coords[0]}; {Coords[1]}; {Coords[2]})";
    }
}
