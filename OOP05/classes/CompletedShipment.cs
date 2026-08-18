using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05.classes
{

    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,string trackingStatus) : base(trackingCode, description, weight, deliveryFee, destination, trackingStatus)
        {
        }

        public override decimal EstimatedCost => Deliveryfree + (Weight * 5);


        public override void PrintShipment()
        {

            Console.WriteLine("Express Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {Deliveryfree} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");

        }
    }
}