using OOP02.classes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            ////Question 1 a) What is the difference between a class and a struct?
            ////Struct:
            ////-Value type.
            //// Best for small objects.
            ////-Copying a struct creates a new independent copy.
            ////- Does not support inheritance.
            ////- Has a default parameterless constructor if one is not defined
            ////Class:
            ////-Reference type.
            ////- Objects are stored on the heap and variables hold references.
            ////- Supports inheritance and OOP features.
            ////-If you create any constructor, the compiler will no longer  generate the default parameterless constructor
            ////===================================================================
            ////b) Why are classes more suitable than structs for large applications?
            //    //it stored in heap and sharing the referrnce
            //    //it allow inhertance and oop concepts (it will reusing code)

            #endregion
            #region Question2
            ////a) Which class is the parent class?
            ////shipment

            ////===================================

            ////b) Which class is the child class?
            ////ExpressShipment

            ////=============================

            ////c) What members are inherited by ExpressShipment?
            ////inherits all accessible members from Shipment


            ////==============================
            ////d) Why is inheritance better than duplicating the same code in multiple classes?
            ////It reduces code duplication, improves code reuse, and makes maintenance easier
            #endregion
            #region Question3
            //DeliveryCenter center = new DeliveryCenter(10);
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Enter shipment {i + 1}Data");
            //    Console.WriteLine("Tracking Code:");
            //    string tracking = Console.ReadLine()!;
            //    Console.WriteLine("Description :");
            //    string descrition = Console.ReadLine()!;
            //    Console.Write("Weight: ");
            //    double weight = double.Parse(Console.ReadLine()!);

            //    Console.Write("Delivery Fee: ");
            //    decimal fee = decimal.Parse(Console.ReadLine()!);

            //    Console.Write("City: ");
            //    string city = Console.ReadLine()!;

            //    Console.Write("Street: ");
            //    string street = Console.ReadLine()!;

            //    Console.Write("Building Number: ");
            //    int building = int.Parse(Console.ReadLine()!);

            //    DeliveryAddress address = new DeliveryAddress(city, street, building);
            //    Shipment shipment = new Shipment(tracking, descrition, weight, fee, address);
            //    if (center.AddShipment(shipment))
            //    {
            //        Console.WriteLine("Shipment added successfully.");
            //    }
            //}
            //Console.WriteLine("\n===== All Shipments =====");

            //for (int i = 0; i < 3; i++)
            //{
            //    if (center[i] != null)
            //    {
            //        center[i]!.PrintShipment();
            //        Console.WriteLine();
            //    }
            //}



            //Console.Write("Enter Tracking Code to search: ");
            //string code = Console.ReadLine()!;

            //Shipment? result = center[code];

            //if (result != null)
            //{
            //    Console.WriteLine("\nShipment Found:");
            //    result.PrintShipment();
            //}
            //else
            //{
            //    Console.WriteLine("Shipment not found.");
            //}

            //// Demonstrate struct copy behavior
            //Console.WriteLine("\n===== Struct Copy Demo =====");

            //DeliveryAddress address1 =
            //    new DeliveryAddress("Cairo", "Nasr City", 10);

            //DeliveryAddress address2 = address1;

            //address2.city = "Alex";

            //Console.WriteLine("Original Address:");
            //Console.WriteLine(address1);

            //Console.WriteLine("Copied Address:");
            //Console.WriteLine(address2);
        


    



            #endregion


    }
}
}
