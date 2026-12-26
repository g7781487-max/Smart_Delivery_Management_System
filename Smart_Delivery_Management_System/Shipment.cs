using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Smart_Delivery_Management_System
{
    public class Shipment
    {
        #region Fields
        private string trackingCode = default!;
        private string description = default!;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;
        #endregion

        #region Properties
        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Tracking Code cannot be null, empty, or whitespace.");

                }
                else
                {
                    trackingCode = value;
                }

            }

        }
        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Description cannot be empty; previous value kept.");

                }
                else
                {
                    description = value;
                }

            }

        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Weight must be greater than zero; previous value kept.");
                }
                else
                {
                    weight = value;
                }
            }

        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value <= 0)
                {
                    Console.WriteLine("DeliveryFee must be greater than zero; previous value kept.");
                }
                else
                {
                    deliveryFee = value;
                }
            }

        }
        public DeliveryAddress Destination { get; set; }
        #endregion

        #region Default Constructor
        public Shipment(string TrackingCode)
        {
            this.TrackingCode = TrackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }

        #endregion

        #region Full Constructor
        public Shipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
        {
            this.TrackingCode = TrackingCode;
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;
            this.Destination = Destination;
        }
        #endregion

        #region EstimatedCost
        public virtual decimal EstimatedCost {
            get
            {
                return  DeliveryFee + (Weight * 5);
            }

        }
        #endregion

        #region UpdateDeliveryFee
        public void UpdateDeliveryFee(decimal newFee)
        {
            
            if (newFee > 0)
                DeliveryFee = newFee;
            else
                Console.WriteLine("Delivery Fee must be greater than zero; previous value kept.");
        }

        #endregion

        #region PrintShipment

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }
        #endregion
    }
}
