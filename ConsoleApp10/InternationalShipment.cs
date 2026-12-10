using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "";
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
                else
                    throw new ArgumentException("Invalid Country");
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    throw new ArgumentException("Invalid Customs Fee");
            }
        }

        // Constructor
        public InternationalShipment(string trackingCode,
                                     string description,
                                     decimal weight,
                                     decimal deliveryFee,
                                     DeliveryAddress destination,
                                     string destinationCountry,
                                     decimal customsFee)
            : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // Estimated Cost
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        // Print Shipment
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine($"Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
    }
}
