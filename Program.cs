using System.Net.Security;

namespace Classes_Allee_Derek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of the Greetings class
            Greetings g = new Greetings();
            g.Welcome();
            // Call the Hello method with a name
            g.Hello("Morgan");
        }
    }
}
