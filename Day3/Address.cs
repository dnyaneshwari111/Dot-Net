using System;
using System.Collections.Generic;
using System.Text;

namespace Day3
{
    public class Address
    {
        public string city { get; set; }
        public string state { get; set; }

        public Address()
        {

        }

        public Address(string city, string state)
        {
            this.city = city;
            this.state = state;
        }
        public void Display()
        {
            Console.WriteLine($"City: {city} State :{state}");
        }
    }
    public class Student
    {
        public int rollno { get; set; }
        public string name { get; set; }
        public  Address a { get; set; }

        public Student(int rollno, string name, Address a)
        {
            this.rollno = rollno;
            this.name = name;
            this.a = a;

        }

        public void Display1()
        {
           // a.Display();
            Console.WriteLine($" Name : {name} Roll no: {rollno} city : {a.city} state :{a.state}");
        }

        static void Main(string[] args)
        {
            Address address = new Address("Pune","Maharashra");
            //address.Display();
            Student s = new Student(11, "Nano", address);
            s.Display1();
        }

    }
}
