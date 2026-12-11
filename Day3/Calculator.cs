using System;
using System.Collections.Generic;
using System.Text;

namespace Day3
{
    internal class Calculator
    {
        public static void CalculateVal(ref int num,out int square,out int cube, out int sum, out int countOfDigit)
        {
            square = num * num;
            cube = num * num * num;
            sum = 0;
            countOfDigit = 0;
            for (int i = num; i > 0; i = i / 10) {

                int digit=i % 10;
                sum=sum+digit;
                countOfDigit++;
            }

        }
        static void Main3(string[] args)
        {
            Console.WriteLine("Enter number");
            int num=int.Parse(Console.ReadLine());
            CalculateVal(ref num, out int square, out int cube, out int sum, out int countOfDigit);
            Console.WriteLine($"Square :{square} cube {cube} sum:{sum} count of digit :{countOfDigit}");

        }
    }
}
