namespace Smart_Delivery_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Delivery Center Name:");
            string name = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(name);

            Console.WriteLine("Enter Tracking Code:");
            string trackingCode = Console.ReadLine();
            Console.WriteLine("Enter Description:");
            string description = Console.ReadLine();
            Console.WriteLine("Enter Weight:");
            decimal.TryParse(Console.ReadLine(), out decimal weight);
            Console.WriteLine("Enter Delivery Fee:");
            decimal.TryParse(Console.ReadLine(), out decimal deliveryFee);
            Console.WriteLine("Enter Destination City:");
            string city = Console.ReadLine();
            Console.WriteLine("Enter Destination Street:");
            string street = Console.ReadLine();
            Console.WriteLine("Enter Building Number:");
            int.TryParse(Console.ReadLine(), out int buildingNumber);
            DeliveryAddress delivery = new DeliveryAddress(city, street, buildingNumber);
            StandardShipment shipment = new StandardShipment(trackingCode, description, weight, deliveryFee, delivery);
            center.AddShipment(shipment);

            Console.WriteLine("Enter Express Tracking Code:");
            string expressTrackingCode = Console.ReadLine();
            Console.WriteLine("Enter Express Description:");
            string expressDescription = Console.ReadLine();
            Console.WriteLine("Enter Express Weight:");
            decimal.TryParse(Console.ReadLine(), out decimal expressWeight);
            Console.WriteLine("Enter Express Delivery Fee:");
            decimal.TryParse(Console.ReadLine(), out decimal expressDeliveryFee);
            Console.WriteLine("Enter Express Destination City:");
            string expressCity = Console.ReadLine();
            Console.WriteLine("Enter Express Destination Street:");
            string expressStreet = Console.ReadLine();
            Console.WriteLine("Enter Express Building Number:");
            int.TryParse(Console.ReadLine(), out int expressBuildingNumber);
            DeliveryAddress address = new DeliveryAddress(expressCity, expressStreet, expressBuildingNumber);

            Console.WriteLine("Enter Express Extra Fee:");
            decimal.TryParse(Console.ReadLine(), out decimal extraFee);
            ExpressShipment expressShipment = new ExpressShipment(expressTrackingCode, expressDescription, expressWeight, expressDeliveryFee, address, extraFee);
            center.AddShipment(expressShipment);

            Console.WriteLine("Enter International Tracking Code:");
            string internationalTrackingCode = Console.ReadLine();
            Console.WriteLine("Enter International Description:");
            string internationalDescription = Console.ReadLine();
            Console.WriteLine("Enter International Weight:");
            decimal.TryParse(Console.ReadLine(), out decimal internationalWeight);
            Console.WriteLine("Enter International Delivery Fee:");
            decimal.TryParse(Console.ReadLine(), out decimal internationalDeliveryFee);
            Console.WriteLine("Enter International Destination City:");
            string internationalCity = Console.ReadLine();
            Console.WriteLine("Enter International Destination Street:");
            string internationalStreet = Console.ReadLine();
            Console.WriteLine("Enter International Building Number:");
            int.TryParse(Console.ReadLine(), out int internationalBuildingNumber);
            DeliveryAddress deliveryAddress = new DeliveryAddress(internationalCity, internationalStreet, internationalBuildingNumber);

            Console.WriteLine("Enter Destination Country:");
            string destinationCountry = Console.ReadLine();

            Console.WriteLine("Enter Customs Fee:");
            decimal.TryParse(Console.ReadLine(), out decimal customsFee);

            InternationalShipment internationalShipment = new InternationalShipment(internationalTrackingCode, internationalDescription, internationalWeight, internationalDeliveryFee, deliveryAddress, destinationCountry, customsFee);

            center.AddShipment(internationalShipment);
            center.PrintAllShipments();

            // Search for a shipment
            Console.WriteLine("Enter Tracking Code to Search:");
            string searchCode = Console.ReadLine();

            try
            {
                Shipment foundShipment = center[searchCode];
                Console.WriteLine("Shipment Found:");
                foundShipment.PrintShipment();
            }
            catch (KeyNotFoundException)
            {
                Console.WriteLine("Shipment Not Found.");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Tracking Code cannot be empty.");
            }
            // Remove a shipment
            Console.WriteLine("Enter Tracking Code to Remove:");
            string removeCode = Console.ReadLine();

            bool isRemoved = center.RemoveShipment(removeCode);

            if (isRemoved)
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            // Print remaining shipments
            Console.WriteLine("Remaining Shipments:");
            center.PrintAllShipments();
        }

    }
}
