using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee) : base(trackingCode, description, weight, deliveryFee)
        {
        }
    }
}
