using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_Allee_Derek
{
    internal class Greetings
    {
        //  Method to display a welcome message
        public void Welcome()
        {
            // Display a welcome message to the console
            Console.WriteLine("Welcome to the C# Programming Class!");
        }
        // Method to display a personalized greeting message
        public void Hello(string name)
        {
            // Display a personalized greeting message to the console
            Console.WriteLine($"{name}, thank you for joining us today!");
        }   
    }
}
