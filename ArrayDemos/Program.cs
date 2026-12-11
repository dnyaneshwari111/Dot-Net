using System.Diagnostics;
using System.Reflection;

namespace ArrayDemos
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
                string[] arr = { "Dnyaneshwari ", "Puja ", "Rucha ", "Aarya ", "Nihira ", "Khushboo ", "Aakansha ", "Divyanshu ", "Jay ", "Snehal " };
                //int num = int.Parse(Console.ReadLine());

                Console.WriteLine("Display all strings : ");
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write(arr[i]);
                }

                Console.WriteLine();
                Console.WriteLine("Display all strings in uppercase : ");
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write(arr[i].ToUpper());
                }
                Console.WriteLine();

                Console.WriteLine("Display all strings in Lowercase : ");
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write(arr[i].ToLower());
                }
                Console.WriteLine();

                Console.WriteLine("Display all strings in ascending : ");
                for (int i = 0; i < arr.Length; i++)
                {
                    Array.Sort(arr);
                    Console.Write(arr[i]);

                }
                Console.WriteLine();


                Console.WriteLine("Display all strings in Decending : ");
                Array.Reverse(arr);
                for (int i = 0; i < arr.Length; i++)
                {

                    Console.Write(arr[i]);

                }
                Console.WriteLine();

                Console.WriteLine("reverse array element : ");
                for (int i = 0; i < arr.Length; i++)
                {
                    char[] charArray = arr[i].ToCharArray();
                    Array.Reverse(charArray);
                    Console.Write(new string(charArray));

                }
                Console.WriteLine();

                Console.WriteLine("Display all strings in reverse : ");
                Array.Reverse(arr);
                for (int i = 0; i < arr.Length; i++)
                {

                    Console.Write(arr[i]);

                }
                Console.WriteLine();


                string max = arr[0];
                Console.WriteLine("Display max length");

                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i].Length > max.Length)
                    {
                        max = arr[i];
                    }
                }
                Console.WriteLine(max);

                string min = arr[0];
                Console.WriteLine("Display min length");

                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i].Length < min.Length)
                    {
                        min = arr[i];
                    }
                }
                Console.WriteLine(min);
            }
        }
    }

