using System;
using System.Collections.Generic;
using System.Text;

namespace Day3
{
    internal class BoxingUnboxingDemo
    {
        static void Main4(string[] args)
        {
            int num = 23;
            object obj = num;
            int b = (int)obj;
            Console.WriteLine(num);
            Console.WriteLine(obj);

        }


    }
}








