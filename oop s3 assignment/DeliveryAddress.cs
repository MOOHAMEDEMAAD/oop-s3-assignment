using System;
using System.Collections.Generic;
using System.Text;

namespace oop_s2_assig
{
    internal struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        public DeliveryAddress()
        {
            City = "cairo";
            Street = "tahrir";
            BuildingNumber = 1;
        }
        public override string ToString()
        {
            return $" {City}  {Street}  {BuildingNumber}";
        }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $" {City}  {Street}  {BuildingNumber}";
        }
    }
}
