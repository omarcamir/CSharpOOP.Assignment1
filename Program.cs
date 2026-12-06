using System.Security.Principal;

namespace CSharpOOP.Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1) Struct & Class
            Console.WriteLine("\nQ1) Struct & Class");
            //a- What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //DeliveryAddress address1 = new DeliveryAddress();
            //DeliveryAddress address2 = address1; // Copying the struct
            //address2.City = "New City"; // Modifying the copy
            //Console.WriteLine("Address1 City: " + address1.City);
            //Console.WriteLine("Address2 City: " + address2.City);

            //Answer: The Orignal struct (address1): unchanged because struct is a value type.

            //b- What happens when a Customer variable is copied into another variable and one variable modifies the object
            //Customer customer1 = new Customer();
            //Customer customer2 = customer1;
            //customer2.Name = "Test";

            //Console.WriteLine($"\nCustomer1 Name: {customer1.Name}");
            //Console.WriteLine($"Customer2 Name: {customer2.Name}");

            //Answer: The Orignal class (customer1): modified because class is a reference type.

            #endregion
          
            
            #region Q2) Struct & Class
            Console.WriteLine("\nQ2) Struct & Class");
            //a-Identify at least three problems with this design from an encapsulation perspective.

            //Answer: 
            //1- the fields are public, they should be private
            //2- We have to use properties to access them.
            //3- we should define constructors.



            //b- How can private fields and public properties improve this design?

            //Answer: they can improve the design by encapsulation of data, and the validation of data before we set fields.

            #endregion


            #region Practical - Smart Delivery Management System
            Console.WriteLine("\nPart 2 Practical");
            Console.WriteLine("\nQ1) Smart Delivery Management System");


            DeliveryAddress d1 = new DeliveryAddress("New Cairo", "Mustafa Kamel Street", 123);
            DeliveryAddress d2 = d1;
            d2 = new DeliveryAddress("Cairo", "Tahrir Street", 456);

            Console.Write("d1: "); d1.GetFullAddress();
            Console.Write("d2: "); d2.GetFullAddress();
            


            #endregion








            Console.ReadKey();
        }

    }
}

#region Theoritical Questions

//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//}
//public class Customer
//{
//    public string Name;
//}

//public struct Shipment
//{
//    public string Description;
//    public double Weight;
//    public decimal DeliveryFee;
//}
#endregion

public struct DeliveryAddress
{
    private string city;
    private string street;

    private int buildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        this.city = city;
        this.street = street;
        this.buildingNumber = buildingNumber;
    }

    public void GetFullAddress()
    {
            Console.WriteLine($"Adress is: City {city}, street {street}, Building Number {buildingNumber}  ");
    }
}