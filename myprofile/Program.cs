using System;

namespace myprofile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string game = "Forza Horizon 5";
            int year = 2021;
            double rating = 9.2;
            decimal ticket1 = 69.99m;
            bool online = true;
            char tier = 'S';

            Console.WriteLine("==========");
            Console.WriteLine("Game: " + game);
            Console.WriteLine("Year: " + year);
            Console.WriteLine("Rating: " + rating);
            Console.WriteLine("Price: " + ticket1);
            Console.WriteLine("Online: " + online);
            Console.WriteLine("Tier: " + tier);
            Console.WriteLine("==========");

            string game2 = "Ghost of Tsushima";
            int year2 = 2020;
            double rating2 = 9.5;
            decimal ticket2 = 59.99m;
            bool online2 = true;
            char tier2 = 'A';

            Console.WriteLine("==========");
            Console.WriteLine("Game: " + game2);
            Console.WriteLine("Year: " + year2);
            Console.WriteLine("Rating: " + rating2);
            Console.WriteLine("Price: " + ticket2);
            Console.WriteLine("Online: " + online2);
            Console.WriteLine("Tier: " + tier2);
            Console.WriteLine("==========");

            Console.WriteLine("Total: " + (ticket1 + ticket2));
        }
    }
}
