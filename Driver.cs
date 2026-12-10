using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4_oop
{
    internal class Driver
    {
        #region Filed&propraty
        private int driverId;

        public int DriverId
        {
            get { return driverId; }
            set
            {
                if (value > 0)
                    driverId = value;
            }
        }
        private string fullName;

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    fullName = value;
            }
        }
        private int phoneNumber;


        public int PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }

        #endregion
        #region constrctor 
        public Driver(int driverId, string fullName, int phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
        #endregion
    }
}
