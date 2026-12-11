using System;
using System.Collections.Generic;
using System.Text;

namespace Day3
{
    internal class EnumDemo
    {
        public enum WeekDays
        {
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
                
        };

        public enum Months
        {
            January, February, March, April, May, June, July, August, September, October, November, December

        };
        static void Main2(string[] args)
        {
            foreach(var item in Enum.GetValues(typeof(WeekDays)))
            {
                Console.WriteLine(item);
            }

            foreach (var i in Enum.GetValues(typeof(Months)))
            {
                Console.WriteLine(i);
            }
        }

    }
}
