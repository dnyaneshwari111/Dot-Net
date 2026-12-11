using System;
using System.Collections.Generic;
using System.Text;

namespace DotnetPractise
{
    class Animal
    {
        public virtual void sound()
        {
            Console.WriteLine("Animal makes sound");
        }
    }
    class Dog : Animal
    {
        public override void sound()
        {
            Console.WriteLine("Dog Barks");
        }
    }
}
