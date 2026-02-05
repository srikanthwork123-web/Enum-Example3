using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Enum_Example3
{
    internal class Program
    {
        // Define the enum
        enum enum_Level
        {//string messages we must write in enum.
            Low,    // 0
            Medium, // 1
            High    // 2
        }
        enum enum_Months
        {
            January = 1, // Start at 1 instead of 0
            February,    // 2
            March,       // 3
            April = 10,  // Explicitly set to 10
            May          // 11 (increments from 10)
        }

        static void Main(string[] args)
        {
            // Use the enum
            var myVar = enum_Level.Medium;
            Console.WriteLine(myVar); // Output: Medium

            //====================enu_months usage =========
            // Convert enum to int (casting)
            int monthValue = Convert.ToInt32(enum_Months.April); // Result: 10/
            string monthname=Convert.ToString(enum_Months.April);//Here we are reading in string format.
            Console.WriteLine(monthname);
            Console.WriteLine(monthValue);

            var status = enum_Level.High;

            switch (status)
            {
                case enum_Level.Low:
                    Console.WriteLine("Priority is Low");
                    break;
                case enum_Level.Medium:
                    Console.WriteLine("Priority is Medium");
                    break;
                case enum_Level.High:
                    Console.WriteLine("Priority is High");
                    break;
            }

        }
    }
}
