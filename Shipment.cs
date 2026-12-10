using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4_oop
{
    internal abstract class Shipment
    {
        #region Fields&Properties
        private string trackingCode;
        
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }
        private string description;

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        private decimal weight;

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        private decimal deliveryFee;
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value >= 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }
        public abstract decimal EstimatedCost
        {
            get;
        }
        #endregion
        #region Constructors
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? deliveryAddress) : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = deliveryAddress ?? new DeliveryAddress();
        }
        public Shipment(string trackingCode)
        {

            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;
        }
        #endregion
        #region Methods
        public virtual bool UpdateDeliveryFee(decimal newFee)
        {
            if (newFee >= 0)
            {
                DeliveryFee = newFee;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(decimal weight)
        {
            if (Weight > 0)
            {
                Weight = weight;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(decimal weight, decimal extraPackingWeight)
        {
            if (Weight > 0 && extraPackingWeight >= 0)
            {
                Weight = weight + extraPackingWeight;
                return true;
            }
            return false;
        }

        public abstract void PrintShipment();
        
        #endregion
    }
}
