using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
                else
                    throw new ArgumentException("Invalid Extra Fee");
            }
        }

        // Constructor
        public ExpressShipment(string trackingCode,
                               string description,
                               decimal weight,
                               decimal deliveryFee,
                               DeliveryAddress destination,
                               decimal extraFee)
            : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        // Estimated Cost
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        // Print Shipment
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }
}
