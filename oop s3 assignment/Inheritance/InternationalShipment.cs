using System;
using System.Collections.Generic;
using System.Text;

namespace oop_s2_assig.Inheritance
{
    internal class InternationalShipment : Shipment
    {
        private decimal _CustomsFee;
        private string _DestinationCountry;
        public decimal CustomsFee
        {
            get { return _CustomsFee; }
            set { if (value >= 0) _CustomsFee = value; }
        }
        public string DestinationCountry
        {
            get { return _DestinationCountry; }
            set { if (!string.IsNullOrEmpty(value)) _DestinationCountry = value; }
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }


        public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal CustomsFee, string DestinationCountry) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            _CustomsFee = CustomsFee;
            _DestinationCountry = DestinationCountry;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: ${CustomsFee}");
            Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
            Console.WriteLine($"Destination Address: {Destination.GetFullAddress()}");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for Shipment {TrackingCode}:");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: ${CustomsFee}");
            Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
        }


    }
}
