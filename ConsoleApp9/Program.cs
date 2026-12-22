
using System;
using System.Text.RegularExpressions;

namespace ConsoleApp9
{

    namespace SmartDeliverySystem
    {
        public class DeliveryAddress
        {
            public string City { get; set; }
            public string Street { get; set; }
            public int BuildingNumber { get; set; }

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return $"{BuildingNumber} {Street}, {City}";
            }
        }

        // OOP04 - Q3
        public class StandardShipment : Shipment, IInsurable
        {
            public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                SetInitialTrackingStatus("In Transit");
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.05m;
            }
        }

        public class ExpressShipment : Shipment, IInsurable
        {
            private decimal _extraFee;

            public decimal ExtraFee
            {
                get { return _extraFee; }
                set
                {
                    if (value >= 0)
                        _extraFee = value;
                }
            }

            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
                SetInitialTrackingStatus("Out For Delivery");
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + ExtraFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Extra Fee", $"{ExtraFee} EGP");
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.08m;
            }
        }

        public class InternationalShipment : Shipment, IInsurable
        {
            private string _destinationCountry = "Unknown";
            private decimal _customsFee;

            public string DestinationCountry
            {
                get { return _destinationCountry; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _destinationCountry = value;
                }
            }

            public decimal CustomsFee
            {
                get { return _customsFee; }
                set
                {
                    if (value >= 0)
                        _customsFee = value;
                }
            }

            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
                SetInitialTrackingStatus("Delivered");
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + CustomsFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment");
                Console.WriteLine();
                PrintCommonDetails(21);
                PrintLine("Destination Country", DestinationCountry, 21);
                PrintLine("Customs Fee", $"{CustomsFee} EGP", 21);
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP", 21);
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.12m;
            }

            // OOP03 - Q9
            public virtual void GenerateCustomsReport()
            {
                Console.WriteLine($"Customs Report - Shipment {TrackingCode}");
                Console.WriteLine($"Destination Country: {DestinationCountry}");
                Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            }
        }

        // OOP03 - Q8
        public sealed class CompletedShipment : Shipment
        {
            public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                SetInitialTrackingStatus("Delivered");
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Completed Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }
        }

        // OOP03 - Q9
        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
            {
            }

            public sealed override void GenerateCustomsReport()
            {
                Console.WriteLine($"Priority Customs Report - Shipment {TrackingCode}");
                Console.WriteLine($"Destination Country: {DestinationCountry}");
                Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            }
        }

        // OOP04 - Q4
        public interface ITrackable
        {
            string GetTrackingStatus();
        }

        // OOP04 - Q5
        public interface IInsurable
        {
            decimal CalculateInsurance();
        }

        // OOP04 - Q6
        public class DeliveryReport
        {
            public void PrintShipment(ITrackable shipment)
            {
                if (shipment == null)
                    return;

                Console.WriteLine(shipment.GetTrackingStatus());
            }

            public void PrintInsurance(IInsurable shipment)
            {
                if (shipment == null)
                    return;

                string name = Regex.Replace(shipment.GetType().Name, "(?<!^)([A-Z])", " $1");
                Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
            }
        }

        // OOP03 - Q5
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

        // OOP03 - Q7
        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                if (shipment == null)
                    return;

                shipment.PrintShipment();
            }
        }

        // OOP04 - Q7
        public class DeliveryCenter
        {
            private Shipment[] _shipments = new Shipment[20];

            public string CenterName { get; set; } = "Unknown";

            // OOP03 - Q5
            public Driver Driver { get; set; }

            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= _shipments.Length)
                        return null;

                    return _shipments[index];
                }
                set
                {
                    if (index >= 0 && index < _shipments.Length)
                        _shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < _shipments.Length; i++)
                    {
                        if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                            return _shipments[i];
                    }

                    return null;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null)
                    return false;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] == null)
                    {
                        _shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                    {
                        _shipments[i] = null;
                        return true;
                    }
                }

                return false;
            }

            public void PrintAllShipments()
            {
                bool isFirst = true;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] == null)
                        continue;

                    if (!isFirst)
                    {
                        DeliveryUtilities.PrintSeparator('-');
                        Console.WriteLine();
                    }

                    isFirst = false;
                    _shipments[i].PrintShipment();
                    Console.WriteLine();
                }

                if (isFirst)
                    Console.WriteLine("No shipments to display.");
            }

            public void PrintTrackingStatuses()
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    ITrackable trackable = _shipments[i] as ITrackable;

                    if (trackable != null)
                        Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        // Q7
        public static class DeliveryUtilities
        {
            public static void PrintSeparator(char symbol = '=')
            {
                Console.WriteLine(new string(symbol, 42));
            }

            public static void PrintSystemTitle(string title = "Smart Delivery Management System", char symbol = '=')
            {
                PrintSeparator(symbol);
                Console.WriteLine(title);
                PrintSeparator(symbol);
            }
        }

        // Theoretical Q3
        // a) What is a static field, and how is it different from an instance field?
        // A static field belongs to the class itself, not to any object. There is only one copy of it, shared
        // between all the objects of the class, and it is accessed through the class name
        // (for example TotalShipmentsCreated). An instance field belongs to each object, so every object has
        // its own copy with its own value.
        //
        // b) What is a static method? Can a static method directly access instance members?
        // A static method belongs to the class and is called through the class name without creating an object.
        // It can't directly access instance members because it doesn't run on a specific object (there is no
        // this). It can only use static members, or use instance members through an object reference.
        //
        // c) What is a static constructor, and when is it executed?
        // A static constructor is a special constructor, without an access modifier or parameters, used to
        // initialize the static members of a class or to do one-time setup. It can't be called manually.
        // It is executed automatically by the runtime only once, before the first object is created or before
        // any static member of the class is accessed for the first time.
        //
        // d) What is a static class? Can you create an object from a static class?
        // A static class is a class declared with the static keyword. It can contain only static members and
        // it can't be inherited. No, we can't create an object from it. It is used for helper and utility
        // methods (for example DeliveryUtilities).

        // Q8
        public static class ShipmentExtensions
        {
            public static string GetSummary(this Shipment shipment)
            {
                if (shipment == null)
                    return string.Empty;

                string type = shipment.GetType().Name;
                if (type.EndsWith("Shipment"))
                    type = type.Substring(0, type.Length - "Shipment".Length);

                type = Regex.Replace(type, "(?<!^)([A-Z])", " $1");

                return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {shipment.TrackingStatus}";
            }

            public static bool IsDelivered(this Shipment shipment)
            {
                if (shipment == null)
                    return false;

                return string.Equals(shipment.TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase);
            }
        }

        // Theoretical Q4
        // a) What is an Extension Method?
        // An extension method lets us add a new method to an existing type without changing its source code,
        // without creating a derived class, and without recompiling the original type. It is called like a
        // normal instance method, for example shipment.GetSummary().
        //
        // b) What keyword must be used in the first parameter of an extension method?
        // The this keyword, placed before the first parameter. That parameter's type is the type being extended.
        //
        // c) Where must an extension method be declared?
        // Inside a static class (which must be non-generic and not nested), as a static method.
        //
        // d) Can an extension method access private members of the class it extends?
        // No. An extension method is actually a static method defined outside the class, so it can only use
        // the accessible (public or internal) members of the type it extends.

        internal class Program
        {
            // Q11
            static void Main(string[] args)
            {
                DeliveryUtilities.PrintSystemTitle();
                Console.WriteLine();
                Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
                Console.WriteLine();

                DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
                Console.WriteLine();

                StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
                Console.WriteLine("Standard Shipment Created");

                ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Pyramids Street", 8), 30);
                Console.WriteLine("Express Shipment Created");

                InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Alexandria", "Corniche Street", 20), "Germany", 100);
                Console.WriteLine("International Shipment Created");

                DeliveryCenter center = new DeliveryCenter();
                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                Console.WriteLine();
                Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
                Console.WriteLine();

                DeliveryUtilities.PrintSystemTitle("Object Copying");
                Console.WriteLine();

                Shipment shipment1 = standard;
                Shipment shipment2 = shipment1;
                Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
                Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
                Console.WriteLine();
                Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");
                Console.WriteLine();

                Shipment copied = shipment1.CopyShipment();
                Console.WriteLine($"Copied Shipment    : {copied.TrackingCode}");
                Console.WriteLine();
                Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, copied)}");
                Console.WriteLine();

                DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');
                Console.WriteLine();

                Shipment shallow = standard.ShallowCopy();
                Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
                Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
                Console.WriteLine();
                Console.WriteLine("Changing copied shipment address...");
                Console.WriteLine();

                shallow.Destination.City = "Giza";
                Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
                Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
                Console.WriteLine();
                Console.WriteLine($"Same Shipment Object : {ReferenceEquals(standard, shallow)}");
                Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallow.Destination)}");
                Console.WriteLine();

                standard.Destination.City = "Cairo";

                DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');
                Console.WriteLine();

                Shipment deep = standard.DeepCopy();
                Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
                Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
                Console.WriteLine();
                Console.WriteLine("Changing copied shipment address...");
                Console.WriteLine();

                deep.Destination.City = "Giza";
                Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
                Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
                Console.WriteLine();
                Console.WriteLine($"Same Shipment Object : {ReferenceEquals(standard, deep)}");
                Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, deep.Destination)}");
                Console.WriteLine();

                DeliveryUtilities.PrintSystemTitle("Extension Methods");
                Console.WriteLine();
                Console.WriteLine(standard.GetSummary());
                Console.WriteLine(express.GetSummary());
                Console.WriteLine(international.GetSummary());
                Console.WriteLine();
                Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
                Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");
                Console.WriteLine();

                // OOP04 - Q8
                DeliveryUtilities.PrintSystemTitle("Assignment 04 Functionality");
                Console.WriteLine();
                center.PrintAllShipments();

                DeliveryUtilities.PrintSystemTitle("Tracking Statuses", '-');
                Console.WriteLine();
                center.PrintTrackingStatuses();
                Console.WriteLine();

                DeliveryReport report = new DeliveryReport();

                DeliveryUtilities.PrintSystemTitle("Insurance", '-');
                Console.WriteLine();
                report.PrintInsurance(standard);
                report.PrintInsurance(express);
                report.PrintInsurance(international);
                Console.WriteLine();

                ITrackable[] trackables = { standard, express, international };
                DeliveryUtilities.PrintSystemTitle("ITrackable[] Tracking Statuses", '-');
                Console.WriteLine();
                foreach (ITrackable trackable in trackables)
                {
                    report.PrintShipment(trackable);
                }

                Console.WriteLine();

                IInsurable[] insurables = { standard, express, international };
                DeliveryUtilities.PrintSystemTitle("IInsurable[] Insurance Values", '-');
                Console.WriteLine();
                foreach (IInsurable insurable in insurables)
                {
                    report.PrintInsurance(insurable);
                }

                Console.WriteLine();

                DeliveryUtilities.PrintSystemTitle("Tracking Status");
                Console.WriteLine();
                standard.UpdateTrackingStatus("Out For Delivery");
                Console.WriteLine(standard.GetTrackingStatus());
                Console.WriteLine();

                DeliveryUtilities.PrintSystemTitle("Static Utilities");
                Console.WriteLine();
                DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
                Console.WriteLine();
                Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
                Console.WriteLine();

                DeliveryUtilities.PrintSystemTitle("Partial Method");
                Console.WriteLine();
                standard.UpdateTrackingStatus("Delivered");
                Console.WriteLine();
                Console.WriteLine($"Declared in Shipment.Tracking.cs and implemented in Shipment.cs, both parts of the same class: {typeof(Shipment).Name}");
                Console.WriteLine();

                DeliveryUtilities.PrintSystemTitle("Assignment Completed");
            }
        }
    }
}
