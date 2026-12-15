using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ASSIGMEN_C__OOP3
{
    internal class Class1
    {
        public class Driver
        {
            public int DriverId { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }

            public Driver(int driverId, string fullName, string phoneNumber)
            {
                DriverId = driverId;
                FullName = fullName;
                PhoneNumber = phoneNumber;
            }
        }

        // =====================================================================
        // Composition: DeliveryAddress is created inside a Shipment and
        // cannot exist without it.
        // =====================================================================
        public class DeliveryAddress
        {
            public string Street { get; set; }
            public string City { get; set; }

            public DeliveryAddress(string street, string city)
            {
                Street = street;
                City = city;
            }
        }

        // =====================================================================
        // Base class (Assignment 02 members + the polymorphic changes)
        // =====================================================================
        public class Shipment
        {
            public string TrackingCode { get; set; }
            public string Description { get; set; }
            public double Weight { get; set; }
            public double DeliveryFee { get; set; }

            // Composition: the Shipment creates its own address.
            public DeliveryAddress Address { get; private set; }

            public Shipment(string trackingCode, string description, double weight,
                            double deliveryFee, string street, string city)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Address = new DeliveryAddress(street, city);
            }

            // Virtual property: each child class can calculate its own cost.
            public virtual double EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            // Method overloading, version 1: sets the weight.
            public void UpdateWeight(double newWeight)
            {
                Weight = newWeight;
            }

            // Method overloading, version 2: sets the weight after adding packing weight.
            public void UpdateWeight(double newWeight, double packingWeight)
            {
                Weight = newWeight + packingWeight;
            }

            // Virtual method: every child class overrides it.
            public virtual void PrintShipment()
            {
                PrintBaseFields(14);
                PrintEstimatedCost(14);
            }

            // Helpers used by the children (shared base fields).
            protected void PrintBaseFields(int labelWidth)
            {
                PrintLine("Tracking Code", TrackingCode, labelWidth);
                PrintLine("Description", Description, labelWidth);
                PrintLine("Weight", ToText(Weight) + " KG", labelWidth);
                PrintLine("Delivery Fee", ToText(DeliveryFee) + " EGP", labelWidth);
            }

            protected void PrintEstimatedCost(int labelWidth)
            {
                PrintLine("Estimated Cost", ToText(EstimatedCost) + " EGP", labelWidth);
            }

            protected static void PrintLine(string label, string value, int labelWidth)
            {
                Console.WriteLine(label.PadRight(labelWidth) + ": " + value);
            }

            // Always uses "." as the decimal separator, whatever the PC's culture is.
            public static string ToText(double number)
            {
                return number.ToString(CultureInfo.InvariantCulture);
            }
        }

        // =====================================================================
        // Standard: uses the inherited EstimatedCost unchanged.
        // =====================================================================
        public class StandardShipment : Shipment
        {
            public StandardShipment(string trackingCode, string description, double weight,
                                    double deliveryFee, string street, string city)
                : base(trackingCode, description, weight, deliveryFee, street, city)
            {
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment");
                PrintBaseFields(14);
                PrintEstimatedCost(14);
            }
        }

        // =====================================================================
        // Express: cost = DeliveryFee + (Weight * 5) + ExtraFee
        // =====================================================================
        public class ExpressShipment : Shipment
        {
            public double ExtraFee { get; set; }

            public ExpressShipment(string trackingCode, string description, double weight,
                                   double deliveryFee, string street, string city,
                                   double extraFee)
                : base(trackingCode, description, weight, deliveryFee, street, city)
            {
                ExtraFee = extraFee;
            }

            public override double EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + ExtraFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                PrintBaseFields(14);
                PrintLine("Extra Fee", ToText(ExtraFee) + " EGP", 14);
                PrintEstimatedCost(14);
            }
        }

        // =====================================================================
        // International: cost = DeliveryFee + (Weight * 5) + CustomsFee
        // Also has a VIRTUAL GenerateCustomsReport() (used for the sealed-method demo).
        // =====================================================================
        public class InternationalShipment : Shipment
        {
            public string DestinationCountry { get; set; }
            public double CustomsFee { get; set; }

            public InternationalShipment(string trackingCode, string description, double weight,
                                         double deliveryFee, string street, string city,
                                         string destinationCountry, double customsFee)
                : base(trackingCode, description, weight, deliveryFee, street, city)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            public override double EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + CustomsFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment");
                PrintBaseFields(19);
                PrintLine("Destination Country", DestinationCountry, 19);
                PrintLine("Customs Fee", ToText(CustomsFee) + " EGP", 19);
                PrintEstimatedCost(19);
            }

            public virtual string GenerateCustomsReport()
            {
                return "Customs report for " + TrackingCode + " to " + DestinationCountry
                       + " (customs fee: " + ToText(CustomsFee) + " EGP)";
            }
        }

        // =====================================================================
        // Sealed method: this override can NOT be overridden again.
        // =====================================================================
        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(string trackingCode, string description, double weight,
                                                 double deliveryFee, string street, string city,
                                                 string destinationCountry, double customsFee)
                : base(trackingCode, description, weight, deliveryFee, street, city,
                       destinationCountry, customsFee)
            {
            }

            public sealed override string GenerateCustomsReport()
            {
                return "[PRIORITY] " + base.GenerateCustomsReport();
            }
        }

        // =====================================================================
        // Sealed class: nobody can inherit from CompletedShipment.
        // =====================================================================
        public sealed class CompletedShipment : Shipment
        {
            public CompletedShipment(string trackingCode, string description, double weight,
                                     double deliveryFee, string street, string city)
                : base(trackingCode, description, weight, deliveryFee, street, city)
            {
            }
        }

        // =====================================================================
        // Static helper: no type checks, it just calls PrintShipment().
        // =====================================================================
        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                shipment.PrintShipment();
            }
        }

        // =====================================================================
        // DeliveryCenter: keeps the array, add/remove, both indexers (from A02)
        // and has a Driver (aggregation).
        // =====================================================================
        public class DeliveryCenter
        {
            private const int MaxShipments = 10;
            private readonly Shipment[] shipments = new Shipment[MaxShipments];
            private int count = 0;

            public Driver Driver { get; set; }

            public int Count
            {
                get { return count; }
            }

            // Returns true when the shipment was added, false when the center is full.
            public bool AddShipment(Shipment shipment)
            {
                if (count == MaxShipments)
                {
                    Console.WriteLine("Delivery center is full.");
                    return false;
                }

                shipments[count] = shipment;
                count++;
                return true;
            }

            public void RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        // Shift the remaining items one place to the left.
                        for (int j = i; j < count - 1; j++)
                        {
                            shipments[j] = shipments[j + 1];
                        }

                        count--;
                        shipments[count] = null;
                        return;
                    }
                }

                Console.WriteLine("Shipment " + trackingCode + " was not found.");
            }

            // Indexer 1: by position (0, 1, 2 ...)
            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= count)
                    {
                        return null;
                    }

                    return shipments[index];
                }
            }

            // Indexer 2: by tracking code (e.g. "SH002")
            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                        {
                            return shipments[i];
                        }
                    }

                    return null;
                }
            }

            public void PrintAllShipments()
            {
                Console.WriteLine("==========================================");
                Console.WriteLine("Delivery Center");
                Console.WriteLine("==========================================");
                Console.WriteLine();

                if (Driver != null)
                {
                    Console.WriteLine("Driver : " + Driver.FullName);
                }

                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine("------------------------------------------");
                    shipments[i].PrintShipment(); // dynamic binding
                }

            }
        }
    }
}