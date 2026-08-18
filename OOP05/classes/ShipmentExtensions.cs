using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05.classes
{
    internal  static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return $"{shipment.TrackingCode}|{shipment.GetType().Name}|{shipment.Weight}|{shipment.TrackingStatus}";
        }
        public static bool IsDelivered(this Shipment shipment) {

            return shipment.TrackingStatus == "Delivered";
        }
    }

    }

