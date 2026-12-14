using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;



        public DeliveryAddress deliveryAddress { get; private set; }



        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!(string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value)))
                    trackingCode = value;
            }

        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!(string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value)))
                    description = value;
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value >= 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }

            private set
            {
                if (value >= 0)
                    deliveryFee = value;
            }
        }


        public virtual decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "UnKnown";
            Weight = 1;
            DeliveryFee = 50;
           

        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight,decimal extraPackingWeight)
        {
            Weight = newWeight+extraPackingWeight;
        }

        public virtual void PrintShipment()
        {
            
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight}");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }
}
