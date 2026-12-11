using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day_3
{
     class Date
    {

        public int dd { get; set; }
        public int mm { get; set; }
        public int yy {  get; set; }

        public Date() : this(1, 1, 2000)
        {
        }
        Date(int dd, int mm, int yy)                
        {
            this.dd = dd;   
            this.mm = mm;   
            this.yy = yy;   
        }   

        Date(int dd,int yy)
        {
            this.dd=dd;
            this.mm = 10;
            this.yy = yy;
        }

        public void showDate(){
            Console.WriteLine($"{dd:D2}-{mm:D2}-{yy:D4}");

        }
        static void Main(string[] args)
        {
            Date d = new Date(10, 2, 2004);
            Date d1 = new Date();
            Date d2=new Date(1,2);

            d.showDate();
            d1.showDate();
            d2.showDate();
        }

    }
}

