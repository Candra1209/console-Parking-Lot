using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parking_Lot.model
{
    internal class ParkingSlot
    {
        private int maxSlot = 5;
        private Vehicle[] vehicleList;

        public ParkingSlot(int maxSlot)
        {
            this.maxSlot = maxSlot;
            this.vehicleList = new Vehicle[maxSlot];
            initialized();

        }

        private void initialized()
        {
            for (int i = 0; i < maxSlot; i++)
            {
                vehicleList[i] = null;
            }
        }

        public int getMax()
        {
            return this.maxSlot;
        }

        public Vehicle[] getStatus()
        {
            return this.vehicleList;
        }

        public string park(Vehicle vehicle)
        {

            for (int i = 0; i < maxSlot; i++)
            {
                if (vehicleList[i] == null)
                {
                    vehicleList[i] = vehicle;
                    vehicleList[i].slot = i+1;
                    return "Allocated slot number : " + (i + 1);
                }
            }

            return "Sorry, Parking slot full";
        }

        public string leave(string da) {

            for (int i = 0; i < maxSlot; i++)
            {
                if (vehicleList[i].dA == da)
                {
                    vehicleList[i] = null;
                    return "Slot number : " + (i + 1) + " is free";
                }
            }

            return "there no vehicle with da : " + da;
        }

        public int checkTotalMotor()
        {
            int total = 0;

            if (vehicleList == null) 
            {
                return 0;
            }

            foreach (var vehicle in vehicleList)
            {
                if (vehicle == null) { continue; }

                string type = vehicle.type.ToUpper();

                if ( type == "MOTOR") 
                {
                    total += 1;
                }
            }

            return total;
        }

        public int checkTotalMobil()
        {
            int total = 0;

            if (vehicleList == null)
            {
                return 0;
            }

            foreach (var vehicle in vehicleList)
            {
                if (vehicle == null) { continue; }
                
                string type = vehicle.type.ToUpper();

                if (type == "MOBIL")
                {
                    total += 1;
                }
            }

            return total;
        }

        public string getOddRegistrationNumber()
        {
            if (vehicleList == null)
            {
                return "tidak ada vehicle di parking lot";
            }

            string result = "";

            foreach (var vehicle in vehicleList)
            {
                string[] strings = vehicle.dA.Split('-');

                int value = int.Parse(strings[1]);

                if (value%2 == 0) 
                {
                    result += vehicle.dA + " ";
                }
            }

            if (result == "")
            {
                return "tidak ada vehicle with odd number";
            }

            return result;
        }

        public string getEvenRegistrationNumber()
        {
            if (vehicleList == null)
            {
                return "tidak ada vehicle di parking lot";
            }

            string result = "";

            foreach (var vehicle in vehicleList)
            {
                string[] strings = vehicle.dA.Split('-');

                int value = int.Parse(strings[1]);

                if (value % 2 != 0)
                {
                    result += vehicle.dA + " ";
                }
            }

            if (result == "")
            {
                return "tidak ada vehicle with odd number";
            }

            return result;
        }

        public string getVehicleRegistraionNumberWithColor(string color) 
        {

            if (vehicleList == null)
            {
                return "tidak ada vehicle with color : " + color;
            }

            string result = "";

            foreach (var vehicle in vehicleList) 
            {
                if(vehicle == null) { continue; }

                if (vehicle.color.ToUpper() == color.ToUpper())
                {
                    result +=  vehicle.dA + ", ";
                }

            }

            if (result == "")
            {
                return "NOT FOUND : " + color;
            }

            return result;
        }

        public string getVehicleSlotWithColor(string color)
        {
            if (vehicleList == null)
            {
                return "tidak ada vehicle with color : " + color;
            }

            string result = "";

            foreach (var vehicle in vehicleList)
            {
                if (vehicle == null) { continue; }

                if (vehicle.color.ToUpper() == color.ToUpper())
                {
                    result +=  vehicle.slot + ", ";
                }

            }

            if (result == "")
            {
                return "NOT FOUND : " + color;
            }

            return result;
        }

        public string getSlotNumberByRegistrationNumber(string registrationNumber)
        {
            if (vehicleList == null)
            {
                return "NOT FOUND : " + registrationNumber;
            }


            foreach (var vehicle in vehicleList)
            {
                if (vehicle == null) { continue; }

                if (vehicle.dA == registrationNumber) 
                {
                    return "vehicle in slot number : " + vehicle.slot;
                }

            }

            return "NOT FOUND : " + registrationNumber;

        }

    }
}
