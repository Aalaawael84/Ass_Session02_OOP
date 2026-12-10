using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
  public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }

        public DeliveryAddress(string city, string street)
        {
            City = city;
            Street = street;
        }

        public override string ToString()
        {
            return $"{City}, {Street}";
        }
    }
}
