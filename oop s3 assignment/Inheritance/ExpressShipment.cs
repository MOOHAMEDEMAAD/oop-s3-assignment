using System;
using System.Collections.Generic;
using System.Text;

namespace oop_s2_assig.Inheritance
{
    internal class ExpressShipment : Shipment
    {
        private decimal _ExtraFee;
        public decimal ExtraFee 
        {
            get { return _ExtraFee; }
            set { if (value >= 0) _ExtraFee = value; }
        }
        
        
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public ExpressShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal ExtraFee) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            _ExtraFee = ExtraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
            Console.WriteLine($"Extra Fee: ${ExtraFee}");
            Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
            Console.WriteLine($"Destination Address: {Destination.GetFullAddress()}");
        }

    }
}
