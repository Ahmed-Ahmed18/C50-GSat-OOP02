using C50_GSat_OOP02;
using System.Diagnostics.Metrics;

class Program
{
    static void Main(string[] args)
    {
        #region part1

        #region Question1
        // a) What is the difference between a class and a struct?

        // solution => 
        // class: Reference Type , Objects are reference-based	, Suitable for complex data
        // struct: Value Type , Cannot inherit from another struct or class , Suitable for small data objects

        // b) Why are classes more suitable than structs for large applications?

        // solution => because they support inheritance, polymorphism, and reference-based relationships. They also make it easier to manage complex data
        #endregion



        #region Question2

        // a) Which class is the parent class?

        // solution => Shipment

        // b) Which class is the child class?

        // solution => ExpressShipment

        // c) What members are inherited by ExpressShipment?

        // solution => The TrackingCode property is inherited from the Shipment class

        // d) Why is inheritance better than duplicating the same code in multiple classes?

        // solution => nheritance promotes code reusability, reduces code duplication, and makes the application easier to maintain and extend

        #endregion

        #endregion

        #region part2

        DeliveryCenter center1;

        Console.WriteLine("Please Enter Delivery Center Name:");
        string centerName = Console.ReadLine()!;

        center1 = new DeliveryCenter(centerName);

        Console.WriteLine("\nEnter Standard Shipment Data");

        Console.Write("Tracking Code: ");
        string tracking1 = Console.ReadLine()!;

        Console.Write("Description: ");
        string description1 = Console.ReadLine()!;

        Console.Write("Weight: ");
        decimal weight1 = decimal.Parse(Console.ReadLine()!);

        Console.Write("Delivery Fee: ");
        decimal fee1 = decimal.Parse(Console.ReadLine()!);

        Console.Write("City: ");
        string city = Console.ReadLine()!;

        Console.Write("Street: ");
        string street = Console.ReadLine()!;

        Console.Write("Building Number: ");
        int buildingNumber = int.Parse(Console.ReadLine()!);

        DeliveryAddress address1 = new DeliveryAddress(city,street,buildingNumber);


        StandardShipment standard1 =new StandardShipment(
             tracking1,
                description1,
                weight1,
                fee1,
                address1
            );

        //-----------------------------------------------------------------

        Console.WriteLine("=======================================");

        Console.WriteLine("\nEnter Express Shipment Data");

        Console.Write("Tracking Code: ");
        string tracking2 = Console.ReadLine()!;

        Console.Write("Description: ");
        string description2 = Console.ReadLine()!;

        Console.Write("Weight: ");
        decimal weight2 = decimal.Parse(Console.ReadLine()!);

        Console.Write("Delivery Fee: ");
        decimal fee2 = decimal.Parse(Console.ReadLine()!);


        Console.Write("Extra Fee: ");
        decimal extraFee = decimal.Parse(Console.ReadLine()!);

        Console.Write("City: ");
        string city2 = Console.ReadLine()!;

        Console.Write("Street: ");
        string street2 = Console.ReadLine()!;

        Console.Write("Building Number: ");
        int buildingNumber2 = int.Parse(Console.ReadLine()!);

        DeliveryAddress address2 = new DeliveryAddress(city2, street2, buildingNumber2);

        ExpressShipment express1 = new ExpressShipment(
                       tracking2,
                       description2,
                       weight2,
                       fee2,
                       address2,
                       extraFee
                   );

        //---------------------------------------------------

        Console.WriteLine("===========================================");

        Console.WriteLine("\nEnter Express Shipment Data");

        Console.Write("Tracking Code: ");
        string tracking3 = Console.ReadLine()!;

        Console.Write("Description: ");
        string description3 = Console.ReadLine()!;

        Console.Write("Weight: ");
        decimal weight3 = decimal.Parse(Console.ReadLine()!);

        Console.Write("Delivery Fee: ");
        decimal fee3 = decimal.Parse(Console.ReadLine()!);

        Console.Write("Destination Country: ");
        string country = Console.ReadLine()!;

        Console.Write("Customs Fee: ");
        decimal customsFee = decimal.Parse(Console.ReadLine()!);

        Console.Write("Extra Fee: ");
        decimal Fee3 = decimal.Parse(Console.ReadLine()!);

        Console.Write("City: ");
        string city3 = Console.ReadLine()!;

        Console.Write("Street: ");
        string street3 = Console.ReadLine()!;

        Console.Write("Building Number: ");
        int buildingNumber3 = int.Parse(Console.ReadLine()!);

        DeliveryAddress address3 = new DeliveryAddress(city3, street3, buildingNumber3);

        InternationalShipment international1 =
                        new InternationalShipment(
                            tracking3,
                            description3,
                            weight3,
                            fee3,
                            address3,
                            country,
                            customsFee
                        );

        //-----------------------------------------------

        Console.WriteLine(center1.AddShipment(standard1) ? "Shipment Added Successfully" : "Delivery Center is Full");
        Console.WriteLine(center1.AddShipment(express1) ? "Shipment Added Successfully" : "Delivery Center is Full");
        Console.WriteLine(center1.AddShipment(international1) ? "Shipment Added Successfully" : "Delivery Center is Full");

        center1.PrintAllShipments();

        Console.Write("\nEnter Tracking Code to Search: ");
        string searchCode = Console.ReadLine()!;

        Shipment foundShipment = center1[searchCode];

        if (foundShipment != null)
        {
            Console.WriteLine("\nShipment Found:");
            foundShipment.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        //-----------------------------------------------------

        Console.Write("\nEnter Tracking Code to Remove: ");
        string removeCode = Console.ReadLine()!;

        bool removed = center1.RemoveShipment(removeCode);

        if (removed)
        {
            Console.WriteLine("shipment removed successfully.");
        }
        else
        {
            Console.WriteLine("shipment not found.");
        }

        center1.PrintAllShipments();

        #endregion
    }
}
