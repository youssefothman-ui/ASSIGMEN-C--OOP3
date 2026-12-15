using System.Globalization;
using static ASSIGMEN_C__OOP3.Class1;

namespace ASSIGMEN_C__OOP3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region             Q1
            //a) What is the difference between Method Overloading and Method Overriding?

            //            Method Overloading:
            //-Having multiple methods with the same name but different parameters in the same class.
            //- It can have different numbers or types of parameters.

            //Method Overriding:
            //- Redefining a parent class method in a child class using the same name and parameters.
            //- It is used to provide a different implementation.

            // b) What is the difference between Static Binding and Dynamic Binding?

            // Static Binding:
            //-The method call is decided at compile time.
            //-Usually happens with method overloading and static methods.

            //Dynamic Binding:
            //-The method call is decided at runtime.
            //- Happens with method overriding using virtual and override methods.
            #endregion


            #region Q2
            //Q2: Sealed Classes and Methods

            //a) What is the purpose of the sealed keyword when applied to a class?

            //- The sealed keyword prevents a class from being inherited by another class.
            //- It means no child classes can be created from it.

            //b) What is the difference between a sealed class and a sealed method?

            //- Sealed Class: Prevents other classes from inheriting from it.
            //- Sealed Method: Prevents child classes from overriding that method again.

            //c) Can a sealed method be overridden? Why?

            //-No, a sealed method cannot be overridden again because it prevents further overriding in child classes.
            //- In C#, a sealed method must be an overridden method using sealed override.

            #endregion


            #region PRACTICAL
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;

                DeliveryCenter center = new DeliveryCenter();
                Console.WriteLine("Welcome to the Smart Delivery Management System.");
                center.Driver = ReadDriver();

                bool running = true;
                while (running)
                {
                    ShowMenu();
                    string choice = ReadText("Choose an option: ");
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1": AddStandardShipment(center); break;
                        case "2": AddExpressShipment(center); break;
                        case "3": AddInternationalShipment(center); break;
                        case "4": center.PrintAllShipments(); break;
                        case "5": PrintWithHelper(center); break;
                        case "6": PrintWithArray(center); break;
                        case "7": SearchShipment(center); break;
                        case "8": RemoveShipmentFromCenter(center); break;
                        case "9": UpdateShipmentWeight(center); break;
                        case "10": center.Driver = ReadDriver(); break;
                        case "11": LoadSampleData(center); break;
                        case "0": running = false; break;
                        default: Console.WriteLine("Wrong option, try again."); break;
                    }

                    Console.WriteLine();
                }

                Console.WriteLine("Goodbye!");
            }

            // ----------------------------- Menu -----------------------------
            static void ShowMenu()
            {
                Console.WriteLine("========== SMART DELIVERY MENU ==========");
                Console.WriteLine("1  Add Standard Shipment");
                Console.WriteLine("2  Add Express Shipment");
                Console.WriteLine("3  Add International Shipment");
                Console.WriteLine("4  Print all shipments (PrintAllShipments)");
                Console.WriteLine("5  Print using DeliveryHelper");
                Console.WriteLine("6  Print using Shipment[] loop");
                Console.WriteLine("7  Search shipment by tracking code");
                Console.WriteLine("8  Remove shipment by tracking code");
                Console.WriteLine("9  Update shipment weight");
                Console.WriteLine("10 Change driver");
                Console.WriteLine("11 Load sample data (assignment example)");
                Console.WriteLine("0  Exit");
                Console.WriteLine("=========================================");
            }

            // ------------------------- Add actions --------------------------
            static void AddStandardShipment(DeliveryCenter center)
            {
                string code = ReadNewTrackingCode(center);
                string description = ReadText("Description: ");
                double weight = ReadNumber("Weight (KG): ");
                double deliveryFee = ReadNumber("Delivery fee (EGP): ");
                string street = ReadText("Street: ");
                string city = ReadText("City: ");

                Shipment shipment = new StandardShipment(code, description, weight, deliveryFee, street, city);
                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Standard shipment added.");
                }
            }

            static void AddExpressShipment(DeliveryCenter center)
            {
                string code = ReadNewTrackingCode(center);
                string description = ReadText("Description: ");
                double weight = ReadNumber("Weight (KG): ");
                double deliveryFee = ReadNumber("Delivery fee (EGP): ");
                string street = ReadText("Street: ");
                string city = ReadText("City: ");
                double extraFee = ReadNumber("Extra fee (EGP): ");

                Shipment shipment = new ExpressShipment(code, description, weight, deliveryFee, street, city, extraFee);
                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Express shipment added.");
                }
            }

            static void AddInternationalShipment(DeliveryCenter center)
            {
                string code = ReadNewTrackingCode(center);
                string description = ReadText("Description: ");
                double weight = ReadNumber("Weight (KG): ");
                double deliveryFee = ReadNumber("Delivery fee (EGP): ");
                string street = ReadText("Street: ");
                string city = ReadText("City: ");
                string country = ReadText("Destination country: ");
                double customsFee = ReadNumber("Customs fee (EGP): ");

                Shipment shipment = new InternationalShipment(code, description, weight, deliveryFee,
                                                              street, city, country, customsFee);
                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("International shipment added.");
                }
            }

            // ------------------------ Print actions -------------------------
            static void PrintWithHelper(DeliveryCenter center)
            {
                Console.WriteLine("Printing Using DeliveryHelper...");
                for (int i = 0; i < center.Count; i++)
                {
                    DeliveryHelper.PrintShipmentDetails(center[i]);
                }
            }

            static void PrintWithArray(DeliveryCenter center)
            {
                // Copy the center's shipments into a Shipment[] with mixed types.
                Shipment[] all = new Shipment[center.Count];
                for (int i = 0; i < center.Count; i++)
                {
                    all[i] = center[i];
                }

                Console.WriteLine("Printing Using Shipment[]...");
                foreach (Shipment s in all)
                {
                    s.PrintShipment(); // the right override runs for each type
                }
            }

            // -------------------- Search / remove / update ------------------
            static void SearchShipment(DeliveryCenter center)
            {
                string code = ReadText("Tracking code to search: ");
                Shipment found = center[code];

                if (found == null)
                {
                    Console.WriteLine("No shipment with tracking code " + code + ".");
                }
                else
                {
                    found.PrintShipment();
                }
            }

            static void RemoveShipmentFromCenter(DeliveryCenter center)
            {
                string code = ReadText("Tracking code to remove: ");

                if (center[code] == null)
                {
                    Console.WriteLine("No shipment with tracking code " + code + ".");
                    return;
                }

                center.RemoveShipment(code);
                Console.WriteLine("Shipment " + code + " removed.");
            }

            static void UpdateShipmentWeight(DeliveryCenter center)
            {
                string code = ReadText("Tracking code: ");
                Shipment shipment = center[code];

                if (shipment == null)
                {
                    Console.WriteLine("No shipment with tracking code " + code + ".");
                    return;
                }

                Console.WriteLine("Current weight: " + Shipment.ToText(shipment.Weight) + " KG");
                Console.WriteLine("1 - Set a new weight");
                Console.WriteLine("2 - Set a new weight + extra packing weight");
                string option = ReadText("Choose 1 or 2: ");

                if (option == "1")
                {
                    double newWeight = ReadNumber("New weight (KG): ");
                    shipment.UpdateWeight(newWeight);            // overload 1
                }
                else if (option == "2")
                {
                    double newWeight = ReadNumber("New weight (KG): ");
                    double packing = ReadNumber("Extra packing weight (KG): ");
                    shipment.UpdateWeight(newWeight, packing);   // overload 2
                }
                else
                {
                    Console.WriteLine("Wrong option, nothing changed.");
                    return;
                }

                Console.WriteLine("Updated weight: " + Shipment.ToText(shipment.Weight) + " KG");
            }

            // --------------------------- Sample data --------------------------
            static void LoadSampleData(DeliveryCenter center)
            {
                if (center.Count > 0)
                {
                    Console.WriteLine("The center already has shipments. Remove them first.");
                    return;
                }

                center.AddShipment(new StandardShipment("SH001", "Laptop", 3, 80, "Tahrir St", "Cairo"));
                center.AddShipment(new ExpressShipment("SH002", "Mobile Phone", 2, 60, "Nasr City St", "Cairo", 30));
                center.AddShipment(new InternationalShipment("SH003", "Television", 8, 120,
                                                             "Zamalek St", "Cairo", "Germany", 100));
                Console.WriteLine("Sample data loaded (3 shipments).");
            }

            // --------------------------- Input helpers ------------------------
            static Driver ReadDriver()
            {
                Console.WriteLine("--- Driver details ---");
                int id = ReadWholeNumber("Driver Id: ");
                string name = ReadText("Full name: ");
                string phone = ReadText("Phone number: ");
                return new Driver(id, name, phone);
            }

            // Keeps asking until the tracking code is not already used.
            static string ReadNewTrackingCode(DeliveryCenter center)
            {
                while (true)
                {
                    string code = ReadText("Tracking code (e.g. SH004): ");
                    if (center[code] == null)
                    {
                        return code;
                    }

                    Console.WriteLine("This tracking code already exists, enter another one.");
                }
            }

            // Keeps asking until the user types something that is not empty.
            static string ReadText(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine();

                    if (input == null)
                    {
                        // End of input (for example Ctrl+Z / Ctrl+D): stop the program.
                        Environment.Exit(0);
                    }

                    if (!string.IsNullOrWhiteSpace(input))
                    {
                        return input.Trim();
                    }

                    Console.WriteLine("This field can't be empty.");
                }
            }

            // Keeps asking until the user types a number of 0 or more.
            // A comma is accepted too, so "2,5" works the same as "2.5".
            static double ReadNumber(string prompt)
            {
                while (true)
                {
                    string input = ReadText(prompt).Replace(',', '.');
                    double value;

                    if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                        && value >= 0)
                    {
                        return value;
                    }

                    Console.WriteLine("Please enter a valid number (0 or more).");
                }
            }

            // Keeps asking until the user types a whole number greater than 0.
            static int ReadWholeNumber(string prompt)
            {
                while (true)
                {
                    string input = ReadText(prompt);
                    int value;

                    if (int.TryParse(input, out value) && value > 0)
                    {
                        return value;
                    }

                    Console.WriteLine("Please enter a whole number greater than 0.");
            #endregion
                }
            }
        }
    }
}
