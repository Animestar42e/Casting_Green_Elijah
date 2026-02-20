using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Casting_Green_Elijah
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Implicit Casting
            Console.WriteLine("Please Enter a number!");
            // The user will enter a number, but it will be stored as a string. We need to convert it to an integer.
            int myFavNum = Convert.ToInt32(Console.ReadLine());
            // Now we can use the number as an integer, and we can do math with it if we want to.
            Console.WriteLine("Your favorite number is " + myFavNum);
            // We can also do math with it, like adding 10 to it.
            Console.WriteLine("Do You like video games? (Please answer with 'true' or 'false')");
            // The user will enter 'true' or 'false', but it will be stored as a string. We need to convert it to a boolean.
            bool isTrue = Convert.ToBoolean(Console.ReadLine());
            // Now we can use the boolean value to determine if the user likes video games or not.
            Console.WriteLine($"It is {isTrue} that I video games!");









        }
    }
}
