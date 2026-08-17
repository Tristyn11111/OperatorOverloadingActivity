using System;
namespace OperatorOverloadingActivity
{
    public class Delivery
    {
        public string Address { get; set; }
        public double DistanceInKm { get; set; }
        public Delivery(string address, double distanceInKm)
        {
            Address = address;
            DistanceInKm = distanceInKm;
        }
        public static bool operator <(Delivery d1, Delivery d2)
        {
            return d1.DistanceInKm < d2.DistanceInKm;
        }
        public static bool operator >(Delivery d1, Delivery d2)
        {
            return d1.DistanceInKm > d2.DistanceInKm;
        }
        public static bool operator <=(Delivery d1, Delivery d2)
        {
            return d1.DistanceInKm <= d2.DistanceInKm;
        }
        public static bool operator >=(Delivery d1, Delivery d2)
        {
            return d1.DistanceInKm >= d2.DistanceInKm;
        }
        public override string ToString()
        {
            return $"{Address} ({DistanceInKm} km)";
        }
    }
}