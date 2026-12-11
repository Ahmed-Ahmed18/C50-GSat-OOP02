using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class ExpressShipment:Shipment
    {
        private decimal extraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,decimal extrafee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extrafee;
        }

        public decimal ExtraFee 
        {
            get
            {
                return extraFee;
            }
            set
            {
                if(value>=0)
                    extraFee = value;
                else
                    Console.WriteLine("Extra Fee must be >= 0");

            }
        
        }
        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + ExtraFee;
            }
        }




    }
}
