using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    public class DeliveryCenter
    {
        
        private Shipment?[] shipments = new Shipment?[20];
        private int count = 0;

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (count >= shipments.Length)
                return false;

            shipments[count] = shipment;
            count++;

            return true;
        }

 
        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];

                return null;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i]?.TrackingCode == trackingCode)
                        return shipments[i];
                }

                return null;
            }
        }

    
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i]?.TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    count--;
                    shipments[count] = null;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("==========================");

            for (int i = 0; i < count; i++)
            {
                shipments[i]?.PrintShipment();
                Console.WriteLine("--------------------------");
            }
        }
    }
}
