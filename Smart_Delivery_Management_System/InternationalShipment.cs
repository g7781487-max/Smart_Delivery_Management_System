using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry = default!;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("DestinationCountry cannot be null, empty, or whitespace; previous value kept");

                }
                else
                {
                    destinationCountry = value;
                }
            }
        }
        private decimal customsFee;

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("CustomsFee cannot be negative; previous value kept.");
                }
                else
                {
                    customsFee = value;
                }
            }
        }

        public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,string DestinationCountry,decimal CustomsFee) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this.DestinationCountry = DestinationCountry;
            this.CustomsFee = CustomsFee;
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5)+CustomsFee;
            }

        }
    }
}
