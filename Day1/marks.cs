using System;
class marks
	{
 		public static void Main(String []args){
		Console.WriteLine("Enter Marks in Maths");
		int Math=int.Parse(Console.ReadLine());
		Console.WriteLine("Enter Marks in Physics");
		int Phy=int.Parse(Console.ReadLine());
		Console.WriteLine("Enter Marks in Chem");
		int Chem=int.Parse(Console.ReadLine());
		
		int total=Math+Phy+Chem;
		
		if(Math>=65 && Phy>=55 &&Chem>=50 && total>=180){
			Console.WriteLine("Eligible");
		}else{
			Console.WriteLine("Not Eligible");
	

	}
}
	}



