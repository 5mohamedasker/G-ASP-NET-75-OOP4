using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment04
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        public string CenterName { get; set; }
        public Driver Driver { get; set; }
        public DeliveryCenter(int size, string centerName)
        {
            shipments = new Shipment[size];
            CenterName = centerName;
        }
        public Shipment this[int index]
        {
            get
            {
                if (index < shipments.Length)
                {
                    return shipments[index];
                }
                return default;

            }
            set
            {
                if (index < shipments.Length)
                    shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (trackingCode == shipments[i].TrackingCode)
                    {
                        return shipments[i];
                    }

                }
                return default;
            }
        }
        public bool AddShipment(Shipment newShipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = newShipment;
                    return true;
                }
            }
            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                    for(int j = i ; j<shipments.Length-1 ; j++)
                        {
                         shipments[j] = shipments[j + 1];
                        }
                    shipments[shipments.Length - 1] = null;
                    return true;
                    }
            }
            return false;

        }
        public void PrintAllShipments()
        {
            foreach (Shipment s in shipments)
            {
                if (s != null)
                    s.PrintShipment();
            }
        }
        public void PrintTrackingStatuses()
        {
            foreach (ITrackable t in shipments)
            {
                if (t == null)
                    return;
                Console.WriteLine(t.GetTrackingStatus());
            }
        }
        public void CalculateInsurance()
        {
            foreach (IInsurable i in shipments)
            {
                if (i == null)
                    return;
                Console.WriteLine(i.CalculateInsurance());
            }
        }
    }
}
