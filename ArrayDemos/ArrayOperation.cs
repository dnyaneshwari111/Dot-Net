using System;
using System.Collections.Generic;
using System.Text;

namespace ArrayDemos
{
    internal class ArrayOperation
    {

        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            while (true)
            {

                Console.WriteLine("1.Display element");
                Console.WriteLine("2.sum of element");
                Console.WriteLine("3. min and max from array element");
                Console.WriteLine("check array is perfect or not");
                Console.WriteLine("check array is prime or not");
                Console.WriteLine("find second smallest element in array");
                Console.WriteLine("find largest smallest element in array");
                Console.WriteLine("sort element in ascending order");
                Console.WriteLine("sort element in descending order");
                Console.WriteLine("Reverse an array");


                Console.WriteLine("Enter Choice");
                int num = int.Parse(Console.ReadLine());

                switch (num)
                {
                    case 1:
                        {

                            Console.WriteLine("Display array element : ");
                            for (int i = 0; i < arr.Length; i++)
                            {
                                Console.Write(arr[i]);
                            }
                            Console.WriteLine();
                        }
                        break;
                    case 2:
                        {
                            Console.WriteLine("Display sum of element : ");
                            int sum = 0;
                            for (int i = 0; i < arr.Length; i++)
                            {
                                sum += arr[i];
                            }
                            Console.WriteLine(sum);

                        }
                        break;
                    case 3:
                        {
                            Console.WriteLine("Display min and max: ");
                            int min = 0;

                            for (int i = 0; i < arr.Length; i++)
                            {
                                if (min > arr[i])
                                {
                                    min = arr[i];
                                }

                            }
                            Console.WriteLine("min element " + arr[min]);
                            //Console.WriteLine("max element " + arr[max]);

                            int max = 0;
                            for (int i = 0; i < arr.Length; i++)
                            {

                                if (max < arr[i])
                                {
                                    max = arr[i];
                                }
                            }
                            Console.WriteLine("max :" + max);
                        }
                        break;

                    case 4:
                        {
                            Console.WriteLine("check element is perfect or not: ");
                            int sum = 0;
                            for (int i = 0; i < arr.Length; i++)
                            {
                                sum += arr[i];
                            }
                            Console.WriteLine(sum);

                        }

                        break;

                    case 5:
                        {
                            Console.WriteLine("check element is prime or not: ");
                            bool isPrime = true;

                            if ()


                                for (int i = 0; i < arr.Length; i++)
                                {


                                }
                        }

                            break;

                    case 8:
                        {

                            Console.WriteLine("Display all element  in ascending : ");
                            for (int i = 0; i < arr.Length; i++)
                            {
                                Array.Sort(arr);
                                Console.Write(arr[i] + " ");

                            }
                            Console.WriteLine();
                        }
                                break;

                            case 9:
                        {
                            Console.WriteLine("Display all element  in descending : ");
                            Array.Reverse(arr);
                            for (int i = 0; i < arr.Length; i++)
                            {

                                Console.Write(arr[i] + " ");

                            }
                            Console.WriteLine();
                        }
                                break;

                            case 10:
                                {
                                    Console.WriteLine("reverse element : ");
                                    Array.Reverse(arr);
                                    for (int i = 0; i < arr.Length; i++)
                                    {

                                        Console.Write(arr[i] + " ");

                                    }
                                    Console.WriteLine();

                                }
                                break;



                            }
                        }
                }
            }
        }
   