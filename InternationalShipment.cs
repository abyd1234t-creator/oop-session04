using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Task_4_oop
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        #region Filed&proparty
        private string destinationCountry;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }
        private decimal customFee;



        public decimal CustomFee
        {
            get
            {
                return customFee;
            }
            set
            {
                if (value >= 0)
                    customFee = value;
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomFee;

        #endregion
        #region method
        public override void PrintShipment() => Console.WriteLine($"            {GetType().Name}\n" +
                            $"Tracking Code: {TrackingCode}\n" +
                            $"Estimated Cost: ${EstimatedCost}\n" +
                            $"DestinationCountry:{DestinationCountry}\n");



        public virtual void CustomsReport()
        {
            string report = $"Shipment {TrackingCode} to {DestinationCountry} has a custom fee of {CustomFee}.";
            Console.WriteLine(report);
        }

        public string GetTrackingStatus()
        {
            return $"Shipment: {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * .12m;
        }
        #endregion
        #region constractor
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? deliveryAddress, string destinationCountry, decimal customFee) : base(trackingCode, description, weight, deliveryFee, deliveryAddress)
        {
            DestinationCountry = destinationCountry;
            CustomFee = customFee;
        }
        #endregion
    }
}
