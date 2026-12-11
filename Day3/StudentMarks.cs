using System;
using System.Collections.Generic;
using System.Text;

namespace Day3
{
     class StudentMarks
    {
        String[] marks;
        public StudentMarks()
        {
            marks = new String[5];
        }

        public string this[int index]
        {
            get { return marks[index]; }
            set { marks[index] = value; }
                
        }
        static void Main5(string[] args)
        {
            StudentMarks m=new StudentMarks();
            m[0] = "Maths :90";
            m[1] = "english :100";
            m[2] = "science :100";
            m[3] = "physics :89";
            m[4] = "chemistry :100";
            foreach (var i in m.marks)
            {
                Console.WriteLine(i);
            }
        }
    }
}
