using System;
using System.Collections.Generic;
using System.Text;

namespace Day3
{
    internal class ClassHierarchy
    {
        public class Vehicle
        {
            public string vehicletype { get; set; }

            public Vehicle(string vehicletype)
            {
                this.vehicletype = vehicletype;
            }

            public void Display()
            {
                Console.WriteLine("Vehicle type :" + vehicletype);
            }

        }
        public class Car : Vehicle
        {

            public string Brand { get; set; }
            public Car(string vehicletype, string brand) : base(vehicletype)
            {
                this.Brand = brand;
            }

            public void DisplayCar()
            {
                Display();
                Console.WriteLine("Vehicle Brand :" + Brand);
            }
        }
        public class ElectricCar:Car
        {
            public int BatteryCapcity { get; set; }

           
            public ElectricCar(string vehicletype, string brand, int BatteryCapacity) : base(vehicletype, brand)
            {
                this.BatteryCapcity = BatteryCapacity;
            }

            public void DisplayEv()
            {
                DisplayCar();
                Console.WriteLine("Vehicle Capacity :" + BatteryCapcity);
            }

        }
        static void Main7(string[] args)
        {
            ElectricCar e = new ElectricCar("Car", "Tesla", 123);
            e.DisplayEv();
     


        }



    }
}
