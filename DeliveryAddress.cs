using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4_oop
{
    internal struct DeliveryAddress
    {
        #region Filed&propraty
        private string city;
        public string City
        {
            get { return city; }
            set { city = value; }
        }
        private string street;
        public string Street
        {
            get { return street; }
            set { street = value; }
        }
        private int buildingNumber;
        public int BuildingNumber
        {
            get { return buildingNumber; }
            set { buildingNumber = value; }
        }

        #endregion
        #region constructors 
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }
        #endregion
        #region Method
        public string GetFullAdrees()
        {
            return $"City: {city}, Street: {street}, Building Number: {buildingNumber}";
        }
        #endregion
    }
}
