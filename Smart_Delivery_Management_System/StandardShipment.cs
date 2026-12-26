using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
        }
    }
}
