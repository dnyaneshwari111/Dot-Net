using System;
using System.Collections.Generic;
using System.Text;

namespace Day3
{
    public struct Book
    {
        public int BookId, Price;
        public String Author,Name;
        int[] arr;

        public Book()
        {
            arr = new int[1];

        }
        public void Display()
        {
            for (int i = 0; i <=1; i++)
            {
                Console.WriteLine("Enter Book Name");
                Name = Console.ReadLine();
                Console.WriteLine("Enter BookId");
                BookId = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Book Price");
                Price = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Book Author");
                Author = Console.ReadLine();

                Console.WriteLine($"Book Name :{Name} Book id : {BookId} Book Price : {Price} Book Author : {Author} " );
            }
            

        }
    }
}
