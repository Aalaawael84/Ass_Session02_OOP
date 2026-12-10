using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    public class Shipment
    {
        // Fields
        private string trackingCode = "";
        private string description = "";
        private decimal weight;
        private decimal deliveryFee;

        // Properties
        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
                else
                    throw new ArgumentException("Invalid Tracking Code");
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
                else
                    throw new ArgumentException("Invalid Description");
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
                else
                    throw new ArgumentException("Invalid Weight");
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value >= 0)
                    deliveryFee = value;
                else
                    throw new ArgumentException("Invalid Delivery Fee");
            }
        }

        public DeliveryAddress Destination { get; set; }

        // Constructor 1
        public Shipment(string trackingCode,
                 string description,
                 decimal weight,
                 decimal deliveryFee,
                 DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Constructor 2
        public Shipment(string trackingCode, string description,
                        decimal weight, DeliveryAddress destination)
            : this(trackingCode, description, weight, 0, destination)
        {
        }

        // Estimated Cost
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
