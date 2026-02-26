using Parking_Lot.model;
using System.Text.RegularExpressions;

namespace Parking_Lot
{
    internal class Program
    {

        static ParkingSlot parkingSlot;

        static void Main(string[] args)
        {
            Console.Write("Masukan Jumlah Slot parkir yang tersedia : ");
            string input = Console.ReadLine();

            int maxParkingSlot = int.Parse(input);

            parkingSlot = new ParkingSlot(maxParkingSlot);

            bool isDone = false;

            while (!isDone)
            {

                Console.WriteLine("WELLCOME TO OUR PARKING LOT");

                Console.WriteLine("[1]. Status ");
                Console.WriteLine("[2]. Park ");
                Console.WriteLine("[3]. Leave ");
                Console.WriteLine("[4]. Total Motor ");
                Console.WriteLine("[5]. Total Mobil ");
                Console.WriteLine("[6]. Get Registration by color ");
                Console.WriteLine("[7]. Get Vehicle slot by color ");
                Console.WriteLine("[8]. Get Vehicle with odd number ");
                Console.WriteLine("[9]. Get Vehicle with even number ");
                Console.WriteLine("[0]. EXIT");

                Console.Write("PILIH MENU : ");
                string menuInputed = Console.ReadLine();

                switch (menuInputed)
                {
                    case "1":

                        status();
                        Console.ReadLine();
                        break;
                    case "2" :

                        parkNewVehicle();
                        Console.ReadLine();
                        break;
                    case "3":

                        leave();
                        Console.ReadLine();
                        break;
                    case "4":

                        getSumMotor();
                        Console.ReadLine();
                        break;
                    case "5":

                        getSumMobil();
                        Console.ReadLine();
                        break;
                    case "6":

                        getRegistrationByColor();
                        Console.ReadLine();
                        break;
                    case "7":

                        getVehicleSlotByColor();
                        Console.ReadLine();
                        break;
                    case "8":

                        getOddRegistration();
                        Console.ReadLine();
                        break;
                    case "9":

                        getEvenRegistration();
                        Console.ReadLine();
                        break;
                    case "0" :
                        isDone = true;
                        break;
                    default:
                        Console.WriteLine("Invalid menu!!");
                        Console.ReadLine();
                        break;
                }

                Console.WriteLine("\n\n");

            }

        }

        public static void status()
        {

            Vehicle[] list = parkingSlot.getStatus();

            Console.WriteLine("{0,-15} |{1,-15} | {2,-15} | {3,5}", "Slot", "ID", "TYPE", "COLOR");
            foreach (var vehicle in list)
            {
                if (vehicle != null)
                {
                    Console.WriteLine("{0,-15} |{1,-15} | {2,-15} | {3,5}", vehicle.slot, vehicle.dA, vehicle.type, vehicle.color);
                }
                ;
                

            }

        }

        public static void parkNewVehicle()
        {
            Console.Write("DA : ");
            string da = Console.ReadLine();

            if (!Regex.IsMatch(da, @"^[A-Z]{2}-\d+-[A-Z]{2}$")) {

                Console.WriteLine("Invalid Registration Format use = XX-1234-XX");
                return;
            }

            Console.Write("type (Mobil/Motor) : ");
            string type = Console.ReadLine();
            Console.Write("Color : ");
            string color = Console.ReadLine();

            if (type.ToUpper() != "MOBIL" && type.ToUpper() != "MOTOR")
            {
                Console.WriteLine("Type must ether MOBIL or MOTOR");
                return;
            }

            Vehicle newVehicle = new Vehicle(da, type, color);
            string response = parkingSlot.park(newVehicle);
            Console.WriteLine(response);
        }

        public static void leave() 
        {
            Console.Write("DA : ");
            string da = Console.ReadLine();

            string result = parkingSlot.leave(da);
            Console.WriteLine(result);
        }

        public static void getSumMotor()
        {
            Console.WriteLine("JUMLAH MOTOR : " + parkingSlot.checkTotalMotor());
        }

        public static void getSumMobil()
        {
            Console.WriteLine("JUMLAH MOBIL : " + parkingSlot.checkTotalMobil());
        }

        public static void getRegistrationByColor()
        {
            Console.Write("color : ");
            string color = Console.ReadLine();

            string result = parkingSlot.getVehicleRegistraionNumberWithColor(color);

            Console.WriteLine(result);
        }

        public static void getVehicleSlotByColor()
        {
            Console.Write("color : ");
            string color = Console.ReadLine();

            string result = parkingSlot.getVehicleSlotWithColor(color);

            Console.WriteLine(result);
        }

        public static void getOddRegistration()
        {
            Console.WriteLine(parkingSlot.getOddRegistrationNumber());
        }

        public static void getEvenRegistration()
        {
            Console.WriteLine(parkingSlot.getEvenRegistrationNumber());
        }
    }
}
