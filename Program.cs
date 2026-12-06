namespace CSharpOOP.Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1) Struct & Class
            Console.WriteLine("\nQ1) Struct & Class");
            //a- What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            DeliveryAddress address1 = new DeliveryAddress();
            DeliveryAddress address2 = address1; // Copying the struct
            address2.City = "New City"; // Modifying the copy
            Console.WriteLine("Address1 City: " + address1.City);
            Console.WriteLine("Address2 City: " + address2.City);

            //Answer: The Orignal struct (address1): unchanged because struct is a value type.

            //b- What happens when a Customer variable is copied into another variable and one variable modifies the object
            Customer customer1 = new Customer();
            Customer customer2 = customer1;
            customer2.Name = "Test";

            Console.WriteLine($"\nCustomer1 Name: {customer1.Name}");
            Console.WriteLine($"Customer2 Name: {customer2.Name}");

            //Answer: The Orignal class (customer1): modified because class is a reference type.

            #endregion

            Console.ReadKey();
        }

    }
}


public struct DeliveryAddress
{
    public string City;
    public string Street;
}
public class Customer
{
    public string Name;
}