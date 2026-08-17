using System;
namespace OperatorOverloadingActivity
{
    public class Temperature
    {
        public double Degrees { get; set; }
        public string Scale { get; set; }
        public Temperature(double degrees, string scale)
        {
            Degrees = degrees;
            Scale = scale;
        }
        // Overload == to compare Degrees and Scale
        public static bool operator ==(Temperature t1, Temperature t2)
        {
            if (ReferenceEquals(t1, t2))
                return true;
            if (t1 is null || t2 is null)
                return false;
            return t1.Degrees == t2.Degrees && t1.Scale == t2.Scale;
        }
        // Overload != (must be defined alongside ==)
        public static bool operator !=(Temperature t1, Temperature t2)
        {
            return !(t1 == t2);
        }
        public override bool Equals(object obj)
        {
            if (obj is Temperature other)
                return this == other;
            return false;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Degrees, Scale);
        }
        public override string ToString()
        {
            return $"{Degrees}°{Scale}";
        }
    }
}