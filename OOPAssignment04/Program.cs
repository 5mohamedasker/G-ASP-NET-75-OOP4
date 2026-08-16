namespace OOPAssignment04
{
    internal class Program
    {
        static void Main()
        {
            #region Question01
            //Q1  Abstraction
            /*a)  What is Abstraction in Object-Oriented Programming?
                      Hide the complex details 
                      and show only the essential and important things to the user.
            */
            /*b)  Why is abstraction considered one of the four pillars of OOP ?
                      Abstraction is a pillar of OOP because it provides a fundamental principle in object design
                      separating what the object does from how it does it
            */
            #endregion
            #region Question02
            //Q2  Abstract Classes vs. Interfaces
            /*a)  What is the difference between an Abstract Class and an Interface?
                      Abstract Class = Base Class containing shared data and behavior + it can impose behavior on derived classes
                      Interface = Contract defines the capabilities or behavior that the class must provide.
            */
            /*b)  When would you choose an Interface instead of an Abstract Class?
                      We choose an Interface when we want to define a common contract or capability 
                      that different, potentially unrelated classes can implement, without requiring
                      them to share a common base class or implementation
            */
            /*c)  Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
                      Abstract Class: class can only inherit from one Abstract Class
                                      because C# does not support multiple inheritance of a class.

                      Interfaces    : The class can implement more than one interface at the same time.
            */
            #endregion

            Driver driver = new Driver()
            {
                DriverId = 13848203,
                FullName = "Mohamed Asker",
                PhoneNumber = "01025091878"
            };

            DeliveryCenter center = new(20, "Cairo");
            center.Driver = driver;

            DeliveryAddress deliveryAddress1 = new("Naser", "Abas", 12);
            StandardShipment standardShipment = new("SH001", "TV", 15, 60, deliveryAddress1);

            DeliveryAddress deliveryAddress2 = new("Alex", "halawlaw", 15);
            ExpressShipment expressShipment = new("SH002", "laptop", 4, 80, deliveryAddress2, 30);

            DeliveryAddress deliveryAddress3 = new("Geza", "Haram", 9);
            InternationalShipment internationalShipment = new("SH003", "Screen", 9, 110, deliveryAddress3, "Germany", 100);


            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            Console.WriteLine("\n\n=========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("=========================================");

            center.PrintAllShipments();

            Console.WriteLine("\n\n=========================================");
            Console.WriteLine("Tracking Statuses from Center.");
            Console.WriteLine("=========================================");
            center.PrintTrackingStatuses();
            Console.WriteLine("\n\n=========================================");
            Console.WriteLine("Calculate Insurance from Center.");
            Console.WriteLine("=========================================");
            center.CalculateInsurance();



            ITrackable[] trackables = { standardShipment , expressShipment , internationalShipment };

            Console.WriteLine("\n\n=========================================");
            Console.WriteLine("Tracking Statuses from ITrackable.");
            Console.WriteLine("=========================================");
            foreach (ITrackable trackable in trackables)
                Console.WriteLine(trackable.GetTrackingStatus());


            IInsurable[] insurables = { standardShipment, expressShipment, internationalShipment };

            Console.WriteLine("\n\n=========================================");
            Console.WriteLine("Calculate Insurance from IInsurable.");
            Console.WriteLine("=========================================");
            foreach (IInsurable insurable in insurables)
                Console.WriteLine(insurable.CalculateInsurance());
            
        }
    }
}
