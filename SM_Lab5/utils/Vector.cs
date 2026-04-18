using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SM_Lab5.utils
{

    public class Vector
    {
        private readonly double[] _components; 

        public int Size => _components.Length;

        public Vector(int size)
        {
            _components = new double[size];
        }

        public Vector(double[] components)
        {
            _components = components.ToArray();
        }

        public Vector(Vector other)
        {
            _components = other._components.ToArray();
        }

        public double this[int index]
        {
            get => _components[index];
            set => _components[index] = value;
        }

        public Vector Copy()
        {
            return new Vector(this);
        }

        public override string ToString()
        {
            return string.Join(" ", _components.Select(c => Math.Round(c, 2)));
        }
        public static Vector operator +(Vector a, Vector b)
        {
            if (a.Size != b.Size)
                throw new ArgumentException($"Размеры векторов не совпадают: {a.Size} и {b.Size}");

            var result = new Vector(a.Size);
            for (int i = 0; i < a.Size; i++)
            {
                result[i] = a[i] + b[i];
            }
            return result;
        }

        public static Vector operator -(Vector a, Vector b)
        {
            if (a.Size != b.Size)
                throw new ArgumentException($"Размеры векторов не совпадают: {a.Size} и {b.Size}");

            var result = new Vector(a.Size);
            for (int i = 0; i < a.Size; i++)
            {
                result[i] = a[i] - b[i];
            }
            return result;
        }

        public static Vector operator *(Vector a, double scalar)
        {
            var result = new Vector(a.Size);
            for (int i = 0; i < a.Size; i++)
            {
                result[i] = a[i] * scalar;
            }
            return result;
        }

        public static Vector operator *(double scalar, Vector a)
        {
            return a * scalar;
        }

        public static Vector operator /(Vector a, double scalar)
        {
            if (scalar == 0)
                throw new DivideByZeroException("Деление на ноль");

            var result = new Vector(a.Size);
            for (int i = 0; i < a.Size; i++)
            {
                result[i] = a[i] / scalar;
            }
            return result;
        }

        public static Vector operator -(Vector a)
        {
            var result = new Vector(a.Size);
            for (int i = 0; i < a.Size; i++)
            {
                result[i] = -a[i];
            }
            return result;
        }
    }
}
