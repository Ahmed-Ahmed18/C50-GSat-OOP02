using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class InternationalShipment : Shipment
    {

        private string destinationCountry;
        public decimal CustomsFee { get; set; }
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
                else
                {
                    Console.WriteLine("invalid country");
                }
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,string destinationcountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationcountry;
            CustomsFee = customsFee;
        }


    }
}
