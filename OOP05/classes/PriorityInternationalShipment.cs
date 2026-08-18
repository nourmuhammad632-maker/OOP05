using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05.classes
{
    internal class PriorityInternationalShipment : InternationalShipment

    {
        public PriorityInternationalShipment(string trackingCode
             , string description,
             decimal weight, decimal deliveryFee
             , DeliveryAddress destination, string? destinationcountry, decimal customsfee,string trackingStatus) : base(trackingCode, description, weight, deliveryFee, destination, destinationcountry, customsfee, trackingStatus)
        {

        }
        public sealed override void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
            Console.WriteLine("Priority");

        }
    }


}
