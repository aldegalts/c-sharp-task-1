using System;

namespace task_1.Models
{
    /// <summary>
    /// Класс «Рациональное число» с числителем и знаменателем.
    /// Знаменатель может быть равен 0.
    /// </summary>
    public class RationalNumber : IEquatable<RationalNumber>, IComparable<RationalNumber>
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        public RationalNumber(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public RationalNumber() : this(0, 1) { }

        /// <summary>
        /// Представление числа в виде строки Numerator/Denominator.
        /// </summary>
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        /// <summary>
        /// Приведение числа к нормальной дроби:
        /// сокращение на НОД, если знаменатель отрицательный — меняем знаки.
        /// </summary>
        public RationalNumber Normalize()
        {
            if (Denominator == 0)
                return new RationalNumber(Numerator, 0);

            int num = Numerator;
            int den = Denominator;

            if (den < 0)
            {
                num = -num;
                den = -den;
            }

            int gcd = Gcd(Math.Abs(num), den);
            return new RationalNumber(num / gcd, den / gcd);
        }

        /// <summary>
        /// Представление числа в виде десятичной дроби (double).
        /// </summary>
        public double ToDouble()
        {
            if (Denominator == 0)
                return Numerator >= 0 ? double.PositiveInfinity : double.NegativeInfinity;

            return (double)Numerator / Denominator;
        }

        /// <summary>
        /// Создание рационального числа из десятичной дроби с заданной точностью.
        /// Точность определяет количество знаков после запятой.
        /// </summary>
        public static RationalNumber FromDouble(double value, int precision)
        {
            if (double.IsInfinity(value) || double.IsNaN(value))
                return new RationalNumber((int)Math.Sign(value), 0);

            int denominator = (int)Math.Pow(10, precision);
            int numerator = (int)Math.Round(value * denominator);

            var result = new RationalNumber(numerator, denominator);
            return result.Normalize();
        }

        #region Перекрытие операторов

        public static RationalNumber operator +(RationalNumber a, RationalNumber b)
        {
            int num = a.Numerator * b.Denominator + b.Numerator * a.Denominator;
            int den = a.Denominator * b.Denominator;
            return new RationalNumber(num, den).Normalize();
        }

        public static RationalNumber operator -(RationalNumber a, RationalNumber b)
        {
            int num = a.Numerator * b.Denominator - b.Numerator * a.Denominator;
            int den = a.Denominator * b.Denominator;
            return new RationalNumber(num, den).Normalize();
        }

        public static RationalNumber operator *(RationalNumber a, RationalNumber b)
        {
            int num = a.Numerator * b.Numerator;
            int den = a.Denominator * b.Denominator;
            return new RationalNumber(num, den).Normalize();
        }

        public static RationalNumber operator /(RationalNumber a, RationalNumber b)
        {
            int num = a.Numerator * b.Denominator;
            int den = a.Denominator * b.Numerator;
            return new RationalNumber(num, den).Normalize();
        }

        #endregion

        #region Операторы сравнения

        public static bool operator ==(RationalNumber? a, RationalNumber? b)
        {
            if (a is null && b is null) return true;
            if (a is null || b is null) return false;
            return a.CompareTo(b) == 0;
        }

        public static bool operator !=(RationalNumber? a, RationalNumber? b)
        {
            return !(a == b);
        }

        public static bool operator <(RationalNumber a, RationalNumber b)
        {
            return a.CompareTo(b) < 0;
        }

        public static bool operator >(RationalNumber a, RationalNumber b)
        {
            return a.CompareTo(b) > 0;
        }

        public static bool operator <=(RationalNumber a, RationalNumber b)
        {
            return a.CompareTo(b) <= 0;
        }

        public static bool operator >=(RationalNumber a, RationalNumber b)
        {
            return a.CompareTo(b) >= 0;
        }

        #endregion

        #region IComparable, IEquatable, Equals, GetHashCode

        public int CompareTo(RationalNumber? other)
        {
            if (other is null) return 1;

            var a = this.Normalize();
            var b = other.Normalize();

            long left = (long)a.Numerator * b.Denominator;
            long right = (long)b.Numerator * a.Denominator;

            return left.CompareTo(right);
        }

        public bool Equals(RationalNumber? other)
        {
            if (other is null) return false;
            return CompareTo(other) == 0;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as RationalNumber);
        }

        public override int GetHashCode()
        {
            var n = Normalize();
            return HashCode.Combine(n.Numerator, n.Denominator);
        }

        #endregion

        /// <summary>
        /// Вычисление наибольшего общего делителя (алгоритм Евклида).
        /// </summary>
        private static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a == 0 ? 1 : a;
        }
    }
}
