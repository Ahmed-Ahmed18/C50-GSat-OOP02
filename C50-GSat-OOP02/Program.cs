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
    }
}
