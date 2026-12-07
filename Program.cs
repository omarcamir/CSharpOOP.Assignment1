using System.ComponentModel.DataAnnotations;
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

            d2.City = "Cairo";
            d2.Street = "Tahrir Street";
            d2.BuildingNumber = 456;

            Console.Write("d1: "); Console.WriteLine(d1.GetFullAddress());
            Console.Write("d2: "); Console.WriteLine(d2.GetFullAddress());



            #endregion


            #region Q2) Ceate a Shipment struct
            Console.WriteLine("\nQ2) Ceate a Shipment struct");

            Shipment sh1 = new Shipment();
            var trackingcode1 = sh1.TrackingCode; 
            //sh1.TrackingCode = "TRK123"; 

            var desc1 = sh1.Description;
            sh1.Description = "It's a shipment description";

            var weight1 = sh1.Weight;
            sh1.Weight = 10.5;

            var deliveryFee1 = sh1.DeliveryFee;
            //sh1.DeliveryFee = 10.5m; // it doesn't work because it's private set

            var dest1 = sh1.Destination;
            sh1.Destination = new DeliveryAddress(
                "New Cairo",
                "Tahrir Street",
                123
            );


            var estimatedCost1 = sh1.EstimatedCost;

            sh1.PrintShipment();


            DeliveryCenter shipment1 = new DeliveryCenter();
            Shipment sh3 = new Shipment("TRK003");

            shipment1.AddShipment(sh3);
           shipment1[0].PrintShipment();
            shipment1["TRK003"].PrintShipment();



            #endregion


            #region Q6) Delivery Center

            Console.WriteLine("\nQ6) Delivery Center");

            DeliveryCenter center = new DeliveryCenter();

            // Read data for three shipments
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = Convert.ToDouble(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNumber = Convert.ToInt32(Console.ReadLine());

                // Create DeliveryAddress
                DeliveryAddress address = new DeliveryAddress(
                    city, street, buildingNumber
                );

                // Create Shipment
                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                // Add Shipment to DeliveryCenter
                bool result = center.AddShipment(shipment);

                if (result)
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery Center is full.");
                }
            }

            // Print all shipments using integer indexer
            Console.WriteLine("\n--- All Shipments ---");

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"\nShipment {i + 1}:");
                center[i].PrintShipment();
            }

            // Search using string indexer
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                Console.WriteLine(
                    $"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}"
                );
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // Demonstrate Struct Copy Behavior
            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress Address1 = new DeliveryAddress(
                "Cairo",
                "Tahrir Street",
                15
            );

            DeliveryAddress copiedAddress = Address1;

            // Modify the copied struct
            copiedAddress.City = "Cairo";
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            // Print both addresses
            Console.WriteLine("Original Address: " +
                Address1.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                copiedAddress.GetFullAddress());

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


#region Practical Questions
public struct DeliveryAddress
{
    private string city;
    private string street;

    private int buildingNumber;

    public string City
    {
        get { return city; }
        set { city = value; }
    }

    public string Street
    {
        get { return street; }
        set { street = value; }
    }

    public int BuildingNumber
    {
        get { return buildingNumber; }
        set { buildingNumber = value; }
    }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        this.city = city;
        this.street = street;
        this.buildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"City: {city}, Street: {street}, Building Number: {buildingNumber}";
    }
}

public struct Shipment
{
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;



    public string TrackingCode  {
        get { return this.trackingCode; }
        //set
        //{
        //    if (!string.IsNullOrWhiteSpace(value))
        //    {
        //        this.trackingCode = value;
        //    }
        //}
    }
    public string Description 
    {
        get 
        { return this.description; 
        }
        set 
        { 
            if (!string.IsNullOrWhiteSpace(value))
            {
                this.description = value;
            }
        } 
    }
    public double Weight 
    {   get 
        {
            return this.weight; 
        } 
        set 
        {
            if(value > 0)
            {
                this.weight = value;
            }
        }
    }
    public decimal DeliveryFee 
    { get
        {
            return this.deliveryFee; 
        } 
        private set 
        {
            if (value >0)
            {
                this.deliveryFee = value;
            }
        }  
    }
    public DeliveryAddress Destination { get; set; }
    public decimal EstimatedCost => DeliveryFee + ((decimal)weight * 5);



    public Shipment()
    {
    }

    public Shipment(string trackingCode)
    {
        this.trackingCode = trackingCode;
        this.description = "Unknown";
        this.weight = 1;
        this.deliveryFee = 50;
        this.Destination = new DeliveryAddress();

    }

    public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
    {
        this.trackingCode = trackingCode;
        this.description = description;
        this.weight = weight;
        this.deliveryFee = deliveryFee;
        this.Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee >0)
        {
            this.deliveryFee = newFee;
        }
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {trackingCode}");
        Console.WriteLine($"Description: {description}");
        Console.WriteLine($"Weight: {weight}");
        Console.WriteLine($"Delivery Fee: {deliveryFee}");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
    }

}

#endregion

#region DeliveryCenter

public struct DeliveryCenter
{
    private Shipment[] shipments;
    public DeliveryCenter()
    {
        shipments = new Shipment[10];
    }
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
            {
                return shipments[index];
            }
            else return default;
        }
        set
        {
            if (index >= 0 && index < shipments.Length)
            {
                this.shipments[index] = value;
            }

        }

    }
    public Shipment this[string index]
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(index))
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == index)
                    {
                        return shipments[i];
                    }
                }

            }
            return default;

        }

    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;

    }



}
#endregion