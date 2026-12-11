using System;
using System.Collections.Generic;
using System.Text;

namespace ArrayDemos
{
    internal class WordCount
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the sentence");
            string sen = Console.ReadLine();

            int word = sen.Split(" ").Length;
            Console.WriteLine("Sentence :"+word);
           
        }
    }
}
