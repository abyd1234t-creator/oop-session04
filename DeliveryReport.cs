using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4_oop
{
    internal class DeliveryReport 
    {
        public void PrintShipment(ITrackable shipment) => Console.WriteLine($"tracking status: {shipment.GetTrackingStatus()}");
        
        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance: {shipment.CalculateInsurance()}");
        }
    }
}
