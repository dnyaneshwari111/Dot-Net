using System;
using System.Collections.Generic;
using System.Text;

namespace Day3
{
    internal class Person
    {
        public int age { get; set; }
        private string name { get; set; }

        public Person(int age, string name)
        {
            this.age = age;
            this.name = name;
        }

        public void display()
        {
            Console.WriteLine($"Name : {name}");
            Console.WriteLine($"Age : {age}");

        }

        class Employee : Person
        {
            public int EmployeeId {  get; set; }

           public Employee( int Age,string Name ,int Id) : base(Age, Name)
            {
                EmployeeId = Id;
            }
            public void displayEmp()
            {
                Console.WriteLine("Emp id : " + EmployeeId);
;            }

        }
        static void Main6(string[] args)
        {
            Employee e = new Employee(22,"Dnyanu", 1);
            e.display();
            e.displayEmp();
               

        }

    }
}
