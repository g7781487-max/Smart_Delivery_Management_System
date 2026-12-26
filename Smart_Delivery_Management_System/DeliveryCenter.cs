using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Smart_Delivery_Management_System
{
    public class DeliveryCenter
    {
        #region Property
        private Shipment[] shipments = new Shipment[20];

        public Shipment[] Shipments
        {
            get { return shipments; }
            set { shipments = value; }
        }
        public string CenterName { get; set; }
        #endregion

        #region CTOR
        public DeliveryCenter(string CenterName)
        {
            this.CenterName = CenterName;
        }
        #endregion

        #region Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    throw new IndexOutOfRangeException("Index is out of range.");
                else
                    return shipments[index];

            }

            set
            {
                if (index < 0 || index >= shipments.Length)
                    Console.WriteLine("Index is out of range.");
                else
                    shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    throw new ArgumentException("TrackingCode cannot be null, empty, or whitespace.");
                else
                    foreach (Shipment Sp1 in shipments)
                    {
                        if (Sp1 != null && Sp1.TrackingCode == trackingCode)
                        {
                            return Sp1;
                        }
                    }
                throw new KeyNotFoundException("Shipment with this TrackingCode was not found");
            }
        }
        #endregion

        #region AddShipment
        public void AddShipment(Shipment sp2)
        {
            bool isAdded = false;
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = sp2;
                    isAdded = true;
                    break;
                }
            }
            if (!isAdded)
                Console.WriteLine("Delivery Center is full. Cannot add more shipments.");
        }
        #endregion

        #region RemoveShipment
        public bool RemoveShipment(string trackingcode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingcode && !string.IsNullOrWhiteSpace(trackingcode))
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region PrintAllShipments
        public void PrintAllShipments()
        {
            foreach (Shipment sp in shipments)
            {
                if (sp != null)
                {
                    sp.PrintShipment();
                }
            }
        }
        #endregion
    }
}
