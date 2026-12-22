using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp9
{ 

    namespace SmartDeliverySystem
    {
        // OOP04 - Q1
        // Q9
        public abstract partial class Shipment
        {
            private string _trackingCode = "Unknown";
            private string _description = "Unknown";
            private decimal _weight = 1;
            private decimal _deliveryFee = 50;
            private DeliveryAddress _destination = new DeliveryAddress("Unknown", "Unknown", 0);

            public string TrackingCode
            {
                get { return _trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _trackingCode = value;
                }
            }

            public string Description
            {
                get { return _description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _description = value;
                }
            }

            public decimal Weight
            {
                get { return _weight; }
                set
                {
                    if (value > 0)
                        _weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return _deliveryFee; }
                private set
                {
                    if (value > 0)
                        _deliveryFee = value;
                }
            }

            public DeliveryAddress Destination
            {
                get { return _destination; }
                set
                {
                    if (value != null)
                        _destination = value;
                }
            }

            protected Shipment(string trackingCode)
                : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
            {
            }

            protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;

                TotalShipmentsCreated++;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            // OOP03 - Q1
            public void UpdateWeight(decimal newWeight)
            {
                if (newWeight > 0)
                    Weight = newWeight;
            }

            public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
            {
                if (newWeight > 0 && extraPackingWeight >= 0)
                    Weight = newWeight + extraPackingWeight;
            }

            protected void PrintCommonDetails(int width = 14)
            {
                PrintLine("Tracking Code", TrackingCode, width);
                PrintLine("Description", Description, width);
                PrintLine("Weight", $"{Weight} KG", width);
                PrintLine("Delivery Fee", $"{DeliveryFee} EGP", width);
            }

            protected static void PrintLine(string label, object value, int width = 14)
            {
                Console.WriteLine($"{label.PadRight(width)}: {value}");
            }

            // OOP04 - Q2
            public abstract decimal EstimatedCost { get; }

            public abstract void PrintShipment();

            // Q1
            public Shipment CopyShipment()
            {
                return DeepCopy();
            }

            // Theoretical Q1
            // a) What happens when you assign one object variable to another object variable?
            // Only the reference is copied. Both variables then refer to the same object in memory,
            // so a change made through one variable is also visible through the other one.
            //
            // b) Does assigning one object to another create a new object? Explain.
            // No. Assignment doesn't create a new object, it just creates another reference to the
            // same existing object. A new object is only created with the new keyword or by a method
            // that builds a copy (like CopyShipment()).
            //
            // c) What is the difference between copying an object and copying its reference?
            // Copying an object creates a new, separate object in memory that holds the same data,
            // so the two objects can change independently. Copying the reference copies only the address
            // of the object, so there is still one object and two variables pointing to it.

            // Q2
            public Shipment ShallowCopy()
            {
                return (Shipment)MemberwiseClone();
            }

            // Q3
            public Shipment DeepCopy()
            {
                Shipment copy = (Shipment)MemberwiseClone();
                copy._destination = new DeliveryAddress(_destination.City, _destination.Street, _destination.BuildingNumber);
                return copy;
            }

            // Theoretical Q2
            // a) What is a Shallow Copy?
            // A shallow copy creates a new object and copies all the fields of the original object into it.
            // Value-type fields are copied by value, but reference-type fields are copied as references only.
            // In C# it can be done with MemberwiseClone().
            //
            // b) What is a Deep Copy?
            // A deep copy creates a new object and also creates new copies of all the objects that it references,
            // so the copy doesn't share anything with the original object.
            //
            // c) What happens to reference-type members when a Shallow Copy is created?
            // The copy and the original refer to the same objects for those members. They are shared,
            // so changing such a member through one object also affects the other object.
            //
            // d) What happens to reference-type members when a Deep Copy is created?
            // Each reference-type member is duplicated into a new object, so the copy has its own independent
            // members. Changing them in the copy doesn't affect the original object.
            //
            // e) Give one situation where Deep Copy would be safer than Shallow Copy.
            // When a copied shipment needs a different address. With a shallow copy, changing the address of the
            // copy would also change the address of the original shipment, but with a deep copy the original
            // address stays unchanged.

            // Q4
            private static int TotalShipmentsCreated;

            // Q5
            static Shipment()
            {
                TotalShipmentsCreated = 0;
                Console.WriteLine("Shipment System Initialized");
            }

            // Q6
            public static int GetTotalShipmentsCreated()
            {
                return TotalShipmentsCreated;
            }

            // Q10
            partial void OnTrackingStatusChanged(string newStatus)
            {
                Console.WriteLine($"Tracking status changed to: {newStatus}");
            }

            // Theoretical Q5
            // a) What is a Partial Class?
            // A partial class is a class whose definition is split into two or more parts using the partial
            // keyword, in the same file or in different files. The compiler combines all the parts into one
            // single class at compile time.
            //
            // b) Why would a developer split one class into multiple files?
            // To organize a large class into logical sections (for example, the main shipment members and the
            // tracking members), to make it easier to read and maintain, to let several developers work on
            // different parts at the same time, and to separate generated code from hand-written code.
            //
            // c) What is a Partial Method?
            // A partial method is a method that is declared in one part of a partial class (declaration only,
            // without a body) and can optionally be implemented in another part. It must return void and
            // it is implicitly private. It is commonly used as an extension hook.
            //
            // d) What happens if a declared partial method has no implementation?
            // The compiler removes the declaration and every call to it at compile time. There is no error
            // and no runtime cost.
        }
    }
}
