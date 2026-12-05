using oop_s2_assig;
using oop_s2_assig.Inheritance;
using oop_s3_assignment.Inheritance;

namespace oop_s3_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //a) overloading-> the same method but different parameters (number of them or tha data type of them or ranking of them)
            //   overriding-> same method , same parameters but different implementation
            //b) static binding-> tha method to be called is determined at compile time and occur in method overloading , method hiding
            //   dynamic binding-> the method to be called is determined at runtime and occur in method overriding
            #endregion
            #region Q2
            //a) that the class cann't be inherited
            //b) sealed class-> a class that cannot be inherited
            //   sealed method-> a method that cannot be overridden
            //c) no it cann't be overridden, because sealing it stops any further overriding in the derived classes, so its implementation stays final
            #endregion
            Console.WriteLine("================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("================================");
            Console.Write("Enter Driver Name:");
            string driverName = Console.ReadLine();
            Console.Write("Enter Driver Phone Number:");
            string driverPhoneNumber = Console.ReadLine();
            int driverId;
            int.TryParse(Console.ReadLine(), out driverId);
            Driver driver = new Driver { DriverId = driverId, FullName = driverName, PhoneNumber = driverPhoneNumber };

            Console.Write("Enter your delivery center Name:");
            string deliveryCenterName = Console.ReadLine();
            DeliveryCenter deliveryCenter = new DeliveryCenter(deliveryCenterName);
            deliveryCenter.Driver = driver;

            Console.WriteLine("Enter Standard Shipment Details......");
            Console.Write("\nTracking Code:");
            string strackingCode = Console.ReadLine();
            Console.Write("\nDescription:");
            string sdescription = Console.ReadLine();
            Console.Write("\nWeight:");
            decimal sweight = decimal.Parse(Console.ReadLine());
            Console.Write("\nDelivery Fee:");
            decimal sdeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nDestination Address");
            Console.Write("\nStreet:");
            string street = Console.ReadLine();
            Console.Write("\nCity:");
            string city = Console.ReadLine();
            Console.Write("\nBuilding Number:");
            int sbuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress destination = new DeliveryAddress(street, city, sbuildingNumber);
            StandardShipment standardShipment = new StandardShipment(strackingCode, sdescription, sweight, sdeliveryFee, destination);
            if (deliveryCenter.AddShipment(standardShipment)) Console.WriteLine(" Standard Shipment Added Successfully.");

            Console.WriteLine("----------------------");

            Console.WriteLine("\nEnter Express Shipment Details.....");
            Console.Write("\nTracking Code:");
            string etrackingCode = Console.ReadLine();
            Console.Write("\nDescription:");
            string edescription = Console.ReadLine();
            Console.Write("\nWeight:");
            decimal eweight = decimal.Parse(Console.ReadLine());
            Console.Write("\nDelivery Fee:");
            decimal edeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nExtra Fee:");
            decimal eextraFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nCity:");
            string ecity = Console.ReadLine();
            Console.Write("\nStreet:");
            string estreet = Console.ReadLine();
            Console.Write("\nBuilding Number:");
            int ebuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress expressDestination = new DeliveryAddress(street, ecity, ebuildingNumber);
            ExpressShipment expressShipment = new ExpressShipment(etrackingCode, edescription, eweight, edeliveryFee, expressDestination, eextraFee);
            if (deliveryCenter.AddShipment(expressShipment)) Console.WriteLine("Express Shipment Added Successfully.");
            Console.WriteLine("--------------------------");

            Console.WriteLine("\nInternational Shipment DEtails.... ");
            Console.Write("\nTracking Code:");
            string itrackingCode = Console.ReadLine();
            Console.Write("\nDescription:");
            string idescription = Console.ReadLine();
            Console.Write("\nWeight:");
            decimal iweight = decimal.Parse(Console.ReadLine());
            Console.Write("\nDelivery Fee:");
            decimal ideliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nCustoms Fee:");
            decimal icustomsFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nCountry:");
            string icountry = Console.ReadLine();
            Console.Write("\nCity:");
            string icity = Console.ReadLine();
            Console.Write("\nStreet:");
            string istreet = Console.ReadLine();
            Console.Write("\nBuilding Number:");
            int ibuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress internationalDestination = new DeliveryAddress(istreet, icity, ibuildingNumber);
            InternationalShipment internationalShipment = new InternationalShipment(itrackingCode, idescription, iweight, ideliveryFee, internationalDestination, icustomsFee, icountry);
            if (deliveryCenter.AddShipment(internationalShipment)) Console.WriteLine("International Shipment Added Successfully.");
            Console.WriteLine("--------------------------");


            Console.WriteLine("===================================================");
            deliveryCenter.PrintAllShipments();
            Console.WriteLine("===================================================");

            DeliveryHelper.PrintShipmentDetails(deliveryCenter[0]);
            DeliveryHelper.PrintShipmentDetails(deliveryCenter[1]);
            DeliveryHelper.PrintShipmentDetails(deliveryCenter[2]);

            Console.WriteLine($"Original Weight : {internationalShipment.Weight}");
            int newWeight;
            if (int.TryParse(Console.ReadLine(), out newWeight))
            {
                internationalShipment.UpdateWeight(newWeight);
            }
            Console.WriteLine($"Updated Weight : {internationalShipment.Weight}");

            Console.WriteLine($"original weight: {standardShipment.Weight}");
            int newStandardWeight,newStandardExtraWeight;
            int.TryParse(Console.ReadLine(), out newStandardWeight);
            if (int.TryParse(Console.ReadLine(), out newStandardExtraWeight))
            {
                standardShipment.UpdateWeight(newStandardWeight,newStandardExtraWeight);
            }
            Console.WriteLine($"Updated weight: {standardShipment.Weight}");

            Shipment[] shipments = { standardShipment, expressShipment, internationalShipment };
            foreach (Shipment s in shipments)
            {
                Console.WriteLine("\n");
                s.PrintShipment();
            }
            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH004", "Camera", 2, 100, internationalDestination, 50, "Germany");
            priority.GenerateCustomsReport();

            


            //Console.Write("enter tracking code to search: ");
            //string searchTrackingCode = Console.ReadLine();
            //Shipment foundShipment = deliveryCenter[searchTrackingCode];
            //if (foundShipment != null)
            //{
            //    Console.WriteLine("Shipment found:");
            //    foundShipment.PrintShipment();
            //}
            //else
            //{
            //    Console.WriteLine("Shipment not found.");
            //}
            //Console.WriteLine("----------------------------------------------------------------------------------------");

            //Console.Write("Enter tracking code to remove shipment: ");
            //string removeTrackingCode = Console.ReadLine();
            //if (deliveryCenter.RemoveShipment(removeTrackingCode))
            //{
            //    Console.WriteLine("Shipment removed successfully.");
            //}
            //else
            //{
            //    Console.WriteLine("Shipment not found.");
            //}
        }
    }
}
