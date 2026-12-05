using OOP_Session01.i;

using System.Runtime.Intrinsics.X86;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            // What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //1- DeliveryAddress is a Value Type(Struct).When it is copied into another variable, a separate copy is created.Any changes made to the copied variable do not affect the original variable.
            // What happens when a Customer variable is copied into another variable and one variable modifies the object
            //2- Customer is a Reference Type.When I modify the object, the changes will affect both variables because they both refer to the same object.

            #endregion

            #region Question2
            //a) Identify at least three problems with this design from an encapsulation perspective.
            //1- All fields are public, so anyone can access and modify them directly from outside the struct

            //2-There is no validation to ensure that Weight is greater than zero

            //3-All fields are public, so anyone can modify the DeliveryFee directly without any restrictions.

            // //) How can private fields and public properties improve this design?
            // 1. Convert Public Fields into Private Fields to hide the data.

            // 2. Use Properties to control access to the data.

            // 3. Add Validation to prevent invalid values, such as negative Weight or DeliveryFee.


            #endregion

            #region Question3


            //DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 10);

            //DeliveryAddress address2 = address1;


            //address2.City = "Fayoum";
            //address2.Street = "El Gomhoria Street";
            //address2.BuildingNumber = 20;

            //Console.WriteLine("Original Address:");
            //Console.WriteLine(address1.GetFullAddress());

            //Console.WriteLine("Copied Address:");
            //Console.WriteLine(address2.GetFullAddress());


            #endregion

            #region Question4


            DeliveryAddress destination = new DeliveryAddress("Cairo", "Tahrir Street", 10);

            Shipment shipment1 = new Shipment(
                "SH001",
                "Laptop",
                3.5,
                20,
                destination
            );


            Console.WriteLine($"Tracking Code: {shipment1.TrackingCode}");
            Console.WriteLine($"Description: {shipment1.Description}");
            Console.WriteLine($"Weight: {shipment1.Weight}");
            Console.WriteLine($"Delivery Fee: {shipment1.DeliveryFee}");
            
            Console.WriteLine($"Estimated Cost: {shipment1.EstimatedCost}");


            #endregion

            I don't know how to solve the  questions. 

        }
    }
}
