using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SA_SDT621_SectionB_Q1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {   //Give the systems fucntions
            Console.WriteLine("Welcome to the Structure of a C# Program Demo!");
            Console.Write("Enter your name: "); //Ask for user name
            string name = Console.ReadLine(); //Assighn name to a veriable
            Console.WriteLine($"Hello, {name}!\n\n" + //Format the output
                "Program Structure Demonstrated:\n"+
                "1. using System : import functionality\n"+
                "2. namespace : organizes code\n"+
                "3. class Program : container for code\n"+
                "4. Main() : entry point of program\n"+
                "5. Comments : explain logic and documentation\n\n"+
                "Program executed successfully\n");
        }
    }
}
