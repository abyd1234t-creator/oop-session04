using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4_oop
{
    internal class DeliveryCenter
    {
        #region  Filed&propraty
        private string centerName;
        public Driver Driver { get; set; }
        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }
        private int capacity = 20;
        private Shipment[] shipments;
        #region Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < capacity && shipments is not null)
                    return shipments[index];
                return null!;
            }
            set
            {
                if (index >= 0 && index < capacity && shipments is not null)
                    shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                if (shipments is not null && !string.IsNullOrWhiteSpace(trackingCode))
                {
                    for (int i = 0; i < capacity; i++)
                    {
                        if (shipments[i] is not null && shipments[i].TrackingCode.ToLower() == trackingCode.ToLower())
                            return shipments[i];
                    }
                }
                return null!;
            }
        }
        #endregion
        #endregion
        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[capacity];
        }
        #region Method      
        public bool AddShipment(Shipment shipment)
        {
            if (shipment is not null && shipments is not null)
            {
                for (int i = 0; i < capacity; i++)
                {
                    if (shipments[i] is null)
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }
            }
            return false;
        }
        public bool RemoveShipment(Shipment shipment)
        {
            if (shipment is not null && shipments is not null)
            {
                for (int i = 0; i < capacity; i++)
                {
                    if (shipments[i] == shipment)
                    {
                        shipments[i] = null!;
                        return true;
                    }
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            if (shipments is not null)
            {
                for (int i = 0; i < capacity; i++)
                {
                    if (shipments[i] is not null)
                    {
                        shipments[i].PrintShipment();
                        Console.WriteLine("===================");
                    }
                }
            }
        }
        public void PrintTrackingStatuses()
        {
            if (shipments is not null)
            {
                for (int i = 0; i < capacity; i++)
                {
                    if (shipments[i] is ITrackable trackable)
                    {

                        Console.WriteLine($"  Status: {trackable.GetTrackingStatus()}");
                    }
                }
            }
        }
        public void PrintInsurance()
        {
            if (shipments is not null)
            {
                for (int i = 0; i < capacity; i++)
                {
                    if (shipments[i] is IInsurable insurable)
                    {

                        Console.WriteLine($" Insurance: {insurable.CalculateInsurance()}");
                    }
                }
            }
        }
        #endregion
    }
}
