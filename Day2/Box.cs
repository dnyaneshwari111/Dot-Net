using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Day_3
{
    internal class Box
    {
        private int height;
        private int width;
        private int depth;

        public Box()
        {
            height = 5;
            width= 6;
            depth= 3;
       }

        public Box(int height, int width, int depth)
        {
            this.height = height;
            this.width = width;
            this.depth = depth;
        }

        public Box(Box b)
        {
            this.height= b.height;
            this.width= b.width;
            this.depth= b.depth;
        }

        public void calculateValue()
        {
            Console.WriteLine(height*width*depth);
        }


        

        static void Main(string[] args)
        {
            Box b=new Box();
            Box b1 = new Box(10, 10,10);

            b.calculateValue();
            b1.calculateValue();


        }
    }
}
