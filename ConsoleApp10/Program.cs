namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*
             A) What is the difference between a class and a struct?
             Class:
             - Reference Type.
             - Copies the reference.
             - Supports inheritance.
             - Can be null.
             - Suitable for complex objects.

             Struct:
             - Value Type.
             - Copies the value.
             - Does not support class inheritance.
             - Cannot be null unless nullable.
             - Suitable for small value objects.

             B) Why are classes more suitable than structs
                for large applications?
             Classes support inheritance, polymorphism,
             and code reusability.

             They reduce code duplication and make large
             applications easier to maintain, organize,
             and extend.
            */
            #endregion


            #region Question 2 (theoritcal)
            /*
             A) Which class is the parent class?
             Answer: Shipment.

             B) Which class is the child class?
             Answer: ExpressShipment.

             C) What members are inherited by ExpressShipment?
             Answer: TrackingCode property.

             D) Why is inheritance better than duplicating
                the same code in multiple classes?

             Answer:
             Inheritance allows code reusability,
             reduces code duplication, improves maintainability,
             and makes the application easier to extend.
            */
            #endregion

            #region Question2
            /* DeliveryAddress address = new DeliveryAddress(
     "Cairo", "Nasr City");

             // Standard Shipment
             StandardShipment standard = new StandardShipment(
                 "SH001", "Laptop", 3, 80, address);

             standard.PrintShipment();

             Console.WriteLine("----------------------");

             // Express Shipment
             ExpressShipment express = new ExpressShipment(
                 "SH002", "Mobile Phone", 2, 60, address, 30);

             express.PrintShipment();

             Console.WriteLine("----------------------");

             // International Shipment
             InternationalShipment international = new InternationalShipment(
                 "SH003", "Television", 8, 120, address, "Germany", 100);

             international.PrintShipment();*/
            #endregion

            #region Question 3

            /*  DeliveryCenter center = new DeliveryCenter("Cairo Center");

              center.AddShipment(standard);
              center.AddShipment(express);
              center.AddShipment(international);

              center.PrintAllShipments();

              // Search by Tracking Code
              Shipment? found = center["SH002"];

              if (found != null)
              {
                  Console.WriteLine("Shipment Found");
                  found.PrintShipment();
              }

              // Remove Shipment
              if (center.RemoveShipment("SH002"))
              {
                  Console.WriteLine("Shipment Removed Successfully");
              }
              else
              {
                  Console.WriteLine("Shipment Not Found");
              }

              // Print Remaining Shipments
              Console.WriteLine("Remaining Shipments:");

              center.PrintAllShipments();*/

            #endregion

            #region Question 4

            /*
             Inheritance Relationship (IS-A):

             Shipment is the parent class.

             StandardShipment inherits from Shipment.
             ExpressShipment inherits from Shipment.
             InternationalShipment inherits from Shipment.

             Inheritance allows code reusability
             and reduces code duplication.
            */

           /*Shipment[] shipmentTypes = new Shipment[3];

            shipmentTypes[0] = standard;
            shipmentTypes[1] = express;
            shipmentTypes[2] = international;

            foreach (Shipment shipment in shipmentTypes)
            {
                shipment.PrintShipment();
                Console.WriteLine("----------------------");
            }*/

            #endregion
        }
    }
}
