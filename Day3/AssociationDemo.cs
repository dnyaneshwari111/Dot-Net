using System;
using System.Collections.Generic;
using System.Text;

namespace Day3
{
    internal class AssociationDemo
    {
        public class Engine
        {
            public int cc {  get; set; }
            public Engine(){}

            public Engine(int cc)
            {
                this.cc = cc;
            }

            public void StartEngine()
            {
                Console.WriteLine($"Engine with {cc} started");
            }
        }

        public class Car
        {
            public string color {  get; set; }
            public string make { get; set; }

            public Engine engine { get; set; }
            public Car()
            {

            }
            public Car(string color, string make,Engine engine)
            {
                this.color= color;
                this.make = make;
                this.engine= engine;
            }


            public void startcar()
            {
                Console.WriteLine($"color: {color} make :{make}");
                engine.StartEngine();
            }

        }
        
        static void Main9(string[] args)
        {
            Engine e = new Engine(1500);
            //e.Display();
            Car c = new Car("Black", "Toyota",e);
            c.startcar();



        }

    }
}
