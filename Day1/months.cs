using System;
class marks
	{
 		public static void Main(String []args){
		
		Console.WriteLine("Enter the number");
		int num=int.Parse(Console.ReadLine());
		
		string month = num switch
		{
		 1=>"Jan",
		 2=>"Feb",
		 3=>"Mar",
		 4=>"Apr",
		 5=>"May",
		 6=>"june",
		 7=>"July",
		 8=>"aug",
		 9=>"sep",
		10=>"oct",
		11=>"nov",
		12=>"dec",
		_=>"Invalid "
		};
		Console.WriteLine(month);
		}
		
	}
	
		


