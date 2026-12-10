using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4_oop
{
    internal class ExpressShipment : Shipment,ITrackable,IInsurable
    {
        private decimal extraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? deliveryAddress, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, deliveryAddress)
        {
            ExtraFee = extraFee;
        }

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public decimal CalculateInsurance()
        {
            return EstimatedCost *.08m;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"            {GetType().Name}\n" +
                             $"Tracking Code: {TrackingCode}\n" +
                            $"Extra Fee: {ExtraFee}\n" +
                            $"Estimated Cost: ${EstimatedCost}\n" );                           
        }
    }
}
