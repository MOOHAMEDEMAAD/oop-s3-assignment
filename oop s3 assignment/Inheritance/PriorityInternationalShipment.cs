using oop_s2_assig;
using oop_s2_assig.Inheritance;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_s3_assignment.Inheritance
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal CustomsFee, string DestinationCountry) : base(TrackingCode, Description, Weight, DeliveryFee, Destination, CustomsFee, DestinationCountry)
        {
        }

        public override sealed void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report:");
            base.GenerateCustomsReport();
        }
    }
}
