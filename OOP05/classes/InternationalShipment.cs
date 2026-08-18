using OOP05.Interfacses;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05.classes
{
    internal class InternationalShipment : Shipment, IInsurable, ITrackable

    {

        //implemention of IInsurable
        public decimal CalculateInsurance()
        {
            return 0.12m * EstimatedCost;
        }
        #region Attributes
        private string? destinationcountry;
        private decimal customsfee;

        #endregion



        #region propety
        public string? DestinationCountry
        {
            get { return destinationcountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationcountry = value;
                }
            }
        }
        public decimal Customsfee
        {
            get
            {
                return customsfee;
            }
            set
            {
                if (value >= 0)
                {
                    customsfee = value;
                }
            }
        }
        public override decimal EstimatedCost
        {
            get { return Deliveryfree + (Weight * 5) + Customsfee; }
        }
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string? destinationcountry, decimal customsfee,string trackingStatus) : base(trackingCode, description, weight, deliveryFee, destination, trackingStatus)
        {
            DestinationCountry = destinationcountry;
            Customsfee = customsfee;
        }



        #endregion
        #region method
        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");

        }
        public virtual void GenerateCustomsReport()
        {



            Console.WriteLine($"Report : {DestinationCountry}");

        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered ";
        }

        #endregion

    }
}
