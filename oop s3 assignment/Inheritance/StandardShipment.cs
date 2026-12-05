using System;
using System.Collections.Generic;
using System.Text;

namespace oop_s2_assig.Inheritance
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
        }
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost; }
        }
    }
}
