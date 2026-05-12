using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace content
{
	public class Program
	{
		public static void Main(string[] args)
		{
			Console.WriteLine("Select an option");
			Console.WriteLine("1.latte");
			Console.WriteLine("2.espresso");
			int choice = int.Parse(Console.ReadLine()!);		
			Console.WriteLine(Selection.Drinks(choice));
		}
	} 
}