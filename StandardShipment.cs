using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Task_4_oop
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? deliveryAddress) : base(trackingCode, description, weight, deliveryFee, deliveryAddress)
        {
        }

        public override decimal EstimatedCost => (DeliveryFee + (Weight * 5));

        public decimal CalculateInsurance()
        {
            return EstimatedCost * .05m;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is ready.";
        }

        public override void PrintShipment() => Console.WriteLine($"            {GetType().Name}\n"+
                            $"Tracking Code: {TrackingCode}\n" +
                            $"Description: {Description}\n" +
                            $"Estimated Cost: ${EstimatedCost}\n");


    }
}

