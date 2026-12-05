using oop_s2_assig;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_s3_assignment.Inheritance
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {

        }
        
    }
}
