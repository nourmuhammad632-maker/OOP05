using OOP05.Interfacses;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05.classes
{
    internal class StandardShipment : Shipment, IInsurable, ITrackable
    {
        //implemention of IInsurable
        public decimal CalculateInsurance()
        {
            return 0.05m * EstimatedCost;
        }
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string trackingStatus ) : base(trackingCode, description, weight, deliveryFee, destination, trackingStatus)
    
            
        {


        }

        public override decimal EstimatedCost => Deliveryfree + (Weight * 5);

        public override void PrintShipment()
        {

            Console.WriteLine("Standard Shipment");
            Console.WriteLine();

            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine("------------------------------------------");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }
    
    }
}
