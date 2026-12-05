using oop_s2_assig.Inheritance;
using oop_s3_assignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_s2_assig
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;
        private string _CenterName;
        public string CenterName
        {
            get { return _CenterName; }
            set { if (!string.IsNullOrEmpty(value)) _CenterName = value; }
        }
        public Driver Driver { get; set; }
        public DeliveryCenter(String CenterName)
        {
            _CenterName = CenterName;
            shipments = new Shipment[20];
            count = 0;
        }
        public bool AddShipment(Shipment shipment)
        {
            if (shipments == null)
            {
                shipments = new Shipment[10];
                count = 0;
            }

            if (count < shipments.Length)
            {
                shipments[count] = shipment;
                count++;
                return true;
            }
            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            if (shipments != null)
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < count - 1; j++)
                        {
                            shipments[j] = shipments[j + 1];
                        }
                        shipments[count - 1] = null;
                        count--;
                        return true;
                    }
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            if (shipments != null)
            {
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine("-------------------------------");
                    shipments[i].PrintShipment();
                }
            }
        }
        public Shipment this[int index]
        {
            get
            {
                if (shipments != null && index >= 0 && index < count)
                    return shipments[index];
                return default;
            }
            set
            {
                if (shipments != null && index >= 0 && index < count)
                    shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                if (shipments != null)
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                            return shipments[i];
                    }
                }
                return default;
            }
        }
    }
}
