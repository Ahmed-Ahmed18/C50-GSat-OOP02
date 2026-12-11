using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] shipments;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;

            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                return default!;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingcode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingcode)
                    {
                        return shipment;
                    }
                }
                return default!;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;

        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for(int j =i; j<shipments.Length-1 ; j++)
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
            Console.WriteLine($"Delivery Center:{CenterName} ");
            Console.WriteLine("===============================");
            foreach (Shipment shipment in shipments) 
            {
                if (shipment != null)
                    shipment.PrintShipment();
                
            } 
        }
    }
}
