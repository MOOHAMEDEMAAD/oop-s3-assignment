using System;
using System.Collections.Generic;
using System.Text;

namespace oop_s2_assig
{
    internal class Shipment
    {
        private string _TrackingCode;
        private string _Description;
        private decimal _Weight;
        private decimal _DeliveryFee;

        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get { return _TrackingCode; }
            private set { if (!string.IsNullOrEmpty(value)) _TrackingCode = value; }
        }
        public string Description
        {
            get { return _Description; }
            set { if (!string.IsNullOrEmpty(value)) _Description = value; }
        }
        public decimal Weight
        {
            get { return _Weight; }
            set { if (value > 0) _Weight = value; }
        }
        public decimal DeliveryFee
        {
            get { return _DeliveryFee; }
            private set { if (value > 0) _DeliveryFee = value; }
        }
        
        public virtual decimal EstimatedCost
        {
            get { return _DeliveryFee + (Weight * 5) ; }
        }

        public Shipment(string _trackingCode)
        {
            _Description = "Unknown";
            _Weight = 1;
            _DeliveryFee = 50;
            Destination = new DeliveryAddress();
            _TrackingCode = _trackingCode;
        }
        public Shipment(string _trackingCode, string _description, decimal _weight, decimal _deliveryFee, DeliveryAddress Destination)
        {
            _TrackingCode = _trackingCode;
            _Description = _description;
            _Weight = _weight;
            _DeliveryFee = _deliveryFee;
            this.Destination = Destination;
        }
        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                _DeliveryFee = newFee;
            }
            return _DeliveryFee;
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {_TrackingCode}\nDescription: {_Description}\nWeight: {_Weight} kg\nDelivery Fee: {_DeliveryFee:C}\nEstimated Cost: {EstimatedCost:C}\nDestination: {Destination.GetFullAddress()}");
        }
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                _Weight = newWeight;
            }
        }
        public void UpdateWeight(decimal newWeight , decimal extraWeight)
        {
            if (newWeight > 0)
            {
                _Weight = newWeight + extraWeight;
            }
        }
    }
}
