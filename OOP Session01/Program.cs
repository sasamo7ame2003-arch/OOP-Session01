namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            1- DeliveryAddress is a Value Type(Struct).When it is copied into another variable, a separate copy is created.Any changes made to the copied variable do not affect the original variable.
            // What happens when a Customer variable is copied into another variable and one variable modifies the object
            2- Customer is a Reference Type.When I modify the object, the changes will affect both variables because they both refer to the same object.

            #endregion
        }
    }
}
