using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatatYpeExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //Breakpoint is used to debugging the code purpose we used
           //FN+f10=>line by line exceution purpose used.
            //variable delaclartion
            int a;
            int b;
            //declaring the variables and along with assign the data
//Syntax:datatype variablename=value;
            int c = 100;
            int d = 200;
            int result = c + d;//here we are adding the 2 variables

            string city = "Hyderabad";
            string state = "Telengana";
            string finalone = city + state;
            Console.WriteLine("The Final String  value is:");
            Console.WriteLine(finalone);
            Console.WriteLine("The Final int value is:");
            Console.WriteLine(result);
            Console.ReadLine();

        }
    }
}
