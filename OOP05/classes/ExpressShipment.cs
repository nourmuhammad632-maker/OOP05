using OOP05.Interfacses;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05.classes
{
    internal class ExpressShipment : Shipment, IInsurable, ITrackable
    {

        //implemention of IInsurable
        public decimal CalculateInsurance()
        {
            return 0.08m * EstimatedCost;
        }
        #region Attribute
        private decimal extrafee;
        #endregion
        #region Property
        public decimal ExtraFee
        {
            get
            {
                return extrafee;

            }
            set
            {
                if (value >= 0)
                {
                    extrafee = value;
                }
            }

        }
        public override decimal EstimatedCost
        {
            get { return Deliveryfree + (Weight * 5) + ExtraFee; }
        }

        #endregion

        #region constructors
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extrafeee, string trackingStatus) : base(trackingCode, description, weight, deliveryFee, destination, trackingStatus)
        {
            ExtraFee = extrafeee;
        }
        #endregion
        #region methods
        public override void PrintShipment()
        {


            Console.WriteLine("Express Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra fee:{ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine("------------------------------------------");




        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }
        #endregion

    }
}
