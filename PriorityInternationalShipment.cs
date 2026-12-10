using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4_oop
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress deliveryAddress, string destinationCountry, decimal customFee) : base(trackingCode, description, weight, deliveryFee, deliveryAddress, destinationCountry, customFee)
        {
        }
        public sealed override void CustomsReport()
        {
            base.CustomsReport();
        }
    }
}
