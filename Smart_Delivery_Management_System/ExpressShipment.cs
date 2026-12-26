using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System
{
    public class ExpressShipment :Shipment
    {

        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set 
            {
                if (value < 0)
                {
                    Console.WriteLine("ExtraFee cannot be negative; previous value kept.");
                }
                else
                {
                    extraFee = value;
                }
            }
        }

        public ExpressShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,decimal ExtraFee) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
          this.ExtraFee = ExtraFee;
            
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5)+ExtraFee;
            }

        }
    }
}
