using C50_GSat_OOP02;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class Shipment
    {
        private string trackingCode;
        private string description;

        private decimal weight;

        private decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }

            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }

            }
        }

        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight =(decimal)value;
                }

            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }

            }
        }


        public  virtual decimal EstimatedCost { get => DeliveryFee + ((decimal)Weight * 5); }


        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress(default!, default!, default))
        {

        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code:" + TrackingCode);
            Console.WriteLine("Description:" + Description);
            Console.WriteLine("Weight:" + Weight);
            Console.WriteLine("Delivery Fee:" + DeliveryFee);
            Console.WriteLine("Estimated Cost:" + EstimatedCost);

        }
    }
}
