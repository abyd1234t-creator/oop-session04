namespace Task_4_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("===========================================");
            string centerName = ReadString("Enter Delivery Center Name: ");
            int choice;
            DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);
            do
            {
                Console.WriteLine("\n===== Add a shipment =====");
                Console.WriteLine("1) Standard");
                Console.WriteLine("2) Express");
                Console.WriteLine("3) International");
                Console.WriteLine("0) Finish");
                choice = ReadInt("Choose: ");
                if (choice != 0)
                {
                    string trackingCode = ReadString("Enter Tracking Code: ");
                    string description = ReadString("Enter Description: ");
                    decimal weight = ReadDecimal("Enter Weight: ");
                    decimal deliveryFee = ReadDecimal("Enter Delivery Fee: ");
                    string city = ReadString("Enter City: ");
                    string street = ReadString("Enter Street: ");
                    int buildingNumber = ReadInt("Enter Building Number: ");
                    DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
                    Shipment shipment = null!;
                    switch (choice)
                    {
                        case 1:
                            {
                               
                                shipment = new StandardShipment(trackingCode, description, weight, deliveryFee, deliveryAddress);
                                break;
                            }
                        case 2:
                            {
                                decimal extraFee = ReadDecimal("Enter Extra Fee: ");
                                shipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, deliveryAddress, extraFee);
                                break;
                            }
                        case 3:
                            {
                                string destinationCountry = ReadString("Enter Destination Country: ");
                                decimal customFee = ReadDecimal("Enter Custom Fee: ");
                                shipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, deliveryAddress, destinationCountry, customFee);
                                break;
                            }
                    }
                    if (deliveryCenter.AddShipment(shipment))
                    {
                        Console.WriteLine("Shipment added successfully");
                    }
                    else
                    {
                        Console.WriteLine("Failed to add shipment");
                    }
                
                }

            } while (choice != 0);

            deliveryCenter.PrintAllShipments();
            Console.WriteLine("           Tracking Status");
            deliveryCenter.PrintTrackingStatuses();
            Console.WriteLine("===========================================");

            Console.WriteLine("            Insurance");
            deliveryCenter.PrintInsurance();
            Console.WriteLine("===========================================");
            // معرفتش ادخل القيم باليوزر لاني مش فاهم اخر نقطتين البشمهندس عمل دا في السيشن عملتها زيه لاني مش فاهم هو عايز اي 
            ITrackable[] trackables =
            {
                new StandardShipment("SH001", "", 12m, 150m, new DeliveryAddress("", "", 12)),
                new ExpressShipment("SH002", "", 12m, 150m, new DeliveryAddress("", "", 12),120m),
                new InternationalShipment("SH001", "", 12m, 150m, new DeliveryAddress("", "", 12),"Germny",500m)
            };
            foreach(ITrackable trackable in trackables)
            {
                Console.WriteLine($"{trackable.GetType().Name}  Tracking Status : {trackable.GetTrackingStatus()}");
            }
            Console.WriteLine("===========================================");

            IInsurable[] insurables =
            {
                new StandardShipment("SH001", "", 12m, 150m, new DeliveryAddress("", "", 12)),
                new ExpressShipment("SH002", "", 12m, 150m, new DeliveryAddress("", "", 12),120m),
                new InternationalShipment("SH001", "", 12m, 150m, new DeliveryAddress("", "", 12),"Germny",500m)
            };
            foreach (IInsurable insurable in insurables)
            {
                Console.WriteLine($"{insurable.GetType().Name}  Insurance : {insurable.CalculateInsurance()}");
            }
            Console.WriteLine("===========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }

        public static string ReadString(string messege)
        {
            string input = null!;
            do
            {
                Console.WriteLine(messege);
                input = Console.ReadLine();

            } while (string.IsNullOrWhiteSpace(input));
            return input;
        }
        public static decimal ReadDecimal(string messege)
        {
            decimal input;
            bool isparsed = true;
            do
            {
                Console.WriteLine(messege);
                isparsed = decimal.TryParse(Console.ReadLine(), out input);
            } while (isparsed == false || input < 0);
            return input;
        }
        public static int ReadInt(string messege)
        {
            int input;
            bool isparsed = true;
            do
            {
                Console.WriteLine(messege);
                isparsed = int.TryParse(Console.ReadLine(), out input);
            } while (isparsed == false || input < 0);
            return input;
        }
        public static int ReadIntInRange(string message, int min, int max)
        {
            int input;
            bool isparsed;
            do
            {
                Console.Write(message);
                isparsed = int.TryParse(Console.ReadLine(), out input) && input >= min && input <= max;
                if (!isparsed)
                    Console.WriteLine("Invalid, enter a number from " + min + " to " + max + ".");
            } while (!isparsed);
            return input;
        }
    }
}
#region point 1,2  
//a-Abstraction is the process of hiding the implementation details and showing only the essential features of an object to the user
//b-Reduces complexity
//Improves maintainability
//Enhances security (hides sensitive details)
//Promotes flexibility and reusability
//2=========================================================================================================
//a-          Abstract Class                          Interface        
// Methods | Can have abstract and concrete methods      |(From C# 8.0) Can have default and static methods
// Fields  | Can have fields                             | Cannot have fields (only constants)
// Access Modifiers | Can use any access modifier        | Members are public by default  
//Inheritance|A class can inherit one abstract class     | A class can implement multiple interfaces
//Constructor | Can have constructors                    | Cannot have constructors
// Purpose |Provide base functionality & common behavior | Define a contract
//b-
//When you want to define a common behavior for unrelated classes
//When you want to achieve loose coupling
//When you want to support multiple inheritance of type
//When you are building a plugin-based or scalable system
//c-
//No
//a class cannot inherit from multiple abstract classes // A class can inherit from one class and implement many interfaces 
#endregion
