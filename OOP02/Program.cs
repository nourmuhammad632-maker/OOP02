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
        }
    }
}
