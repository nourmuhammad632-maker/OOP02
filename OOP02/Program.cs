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
            #region Question4
            //Console.Write("Enter Delivery Center Name: ");
            //string centerName = Console.ReadLine()!;

            //DeliveryCenter center = new DeliveryCenter(centerName);


            //// ================= Standard Shipment =================

            //Console.WriteLine("\nEnter Standard Shipment Data");

            //Console.Write("Tracking Code: ");
            //string sTracking = Console.ReadLine()!;

            //Console.Write("Description: ");
            //string sDescription = Console.ReadLine()!;

            //Console.Write("Weight: ");
            //decimal sWeight = decimal.Parse(Console.ReadLine()!);

            //Console.Write("Delivery Fee: ");
            //decimal sFee = decimal.Parse(Console.ReadLine()!);

            //Console.Write("City: ");
            //string sCity = Console.ReadLine()!;

            //Console.Write("Street: ");
            //string sStreet = Console.ReadLine()!;

            //Console.Write("Building Number: ");
            //int sBuilding = int.Parse(Console.ReadLine()!);

            //DeliveryAddress sAddress = new DeliveryAddress(sCity, sStreet, sBuilding);

            //StandardShipment standard = new StandardShipment(sTracking, sDescription,sWeight,sFee,sAddress);

            //center.AddShipment(standard);
            //Console.WriteLine("Shipment Added Successfully.");


            //// ================= Express Shipment =================

            //Console.WriteLine("\nEnter Express Shipment Data");

            //Console.Write("Tracking Code: ");
            //string eTracking = Console.ReadLine()!;

            //Console.Write("Description: ");
            //string eDescription = Console.ReadLine()!;

            //Console.Write("Weight: ");
            //decimal eWeight = decimal.Parse(Console.ReadLine()!);

            //Console.Write("Delivery Fee: ");
            //decimal eFee = decimal.Parse(Console.ReadLine()!);

            //Console.Write("Extra Fee: ");
            //decimal extraFee = decimal.Parse(Console.ReadLine()!);

            //Console.Write("City: ");
            //string eCity = Console.ReadLine()!;

            //Console.Write("Street: ");
            //string eStreet = Console.ReadLine()!;

            //Console.Write("Building Number: ");
            //int eBuilding = int.Parse(Console.ReadLine()!);

            //DeliveryAddress eAddress = new DeliveryAddress(eCity, eStreet, eBuilding);

            //ExpressShipment express = new ExpressShipment(eTracking, eDescription, eWeight, eFee, eAddress, extraFee);
            //center.AddShipment(express);
            //Console.WriteLine("Shipment Added Successfully.");


            //// ================= International Shipment =================

            //Console.WriteLine("\nEnter International Shipment Data");

            //Console.Write("Tracking Code: ");
            //string iTracking = Console.ReadLine()!;

            //Console.Write("Description: ");
            //string iDescription = Console.ReadLine()!;

            //Console.Write("Weight: ");
            //decimal iWeight = decimal.Parse(Console.ReadLine()!);

            //Console.Write("Delivery Fee: ");
            //decimal iFee = decimal.Parse(Console.ReadLine()!);

            //Console.Write("Destination Country: ");
            //string country = Console.ReadLine()!;

            //Console.Write("Customs Fee: ");
            //decimal customsFee = decimal.Parse(Console.ReadLine()!);

            //Console.Write("City: ");
            //string iCity = Console.ReadLine()!;

            //Console.Write("Street: ");
            //string iStreet = Console.ReadLine()!;

            //Console.Write("Building Number: ");
            //int iBuilding = int.Parse(Console.ReadLine()!);

            //DeliveryAddress iAddress = new DeliveryAddress(iCity, iStreet, iBuilding);

            //InternationalShipment international = new InternationalShipment(iTracking, iDescription,iWeight,iFee,iAddress,country, customsFee);

            //center.AddShipment(international);
            //Console.WriteLine("Shipment Added Successfully.");


            //// ================= Print All =================

            //Console.WriteLine("\nAll Shipments:");
            //center.PrintAllShipments();


            //// ================= Search =================

            //Console.Write("\nEnter Tracking Code To Search: ");
            //string searchCode = Console.ReadLine()!;

            //Shipment? shipment = center[searchCode];

            //if (shipment != null)
            //{
            //    Console.WriteLine("Shipment Found:");
            //    shipment.PrintShipment();
            //}
            //else
            //{
            //    Console.WriteLine("Shipment Not Found.");
            //}


            //// ================= Remove =================

            //Console.Write("\nEnter Tracking Code To Remove: ");
            //string removeCode = Console.ReadLine()!;

            //if (center.RemoveShipment(removeCode))
            //{
            //    Console.WriteLine("Shipment Removed Successfully.");
            //}
            //else
            //{
            //    Console.WriteLine("Shipment Not Found.");
            //}


            //// ================= Print Remaining =================

            //Console.WriteLine("\nRemaining Shipments:");
            //center.PrintAllShipments();

            #endregion


        }
    }
}
