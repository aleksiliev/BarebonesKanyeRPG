using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanyeRPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int health = 100;
            Console.WriteLine("Welcome to YZY RPG!");
            Console.WriteLine("You suddenly wake up as Kanye West in a dark alley and you see an angry mob what do you do?");
            Console.WriteLine("Try to calm down the mob.");
            Console.WriteLine("Run away.");
            int choice = int.Parse(Console.ReadLine());
            if (choice == 1)
            {
                Console.WriteLine("You tried to calm the mob down but you get beaten up and you lose 99% of your health!");
                health -= 99;
            }
            else
            {
                if (choice == 2)
                Console.WriteLine("You succesfully ran away and got 25 health!");
                health += 25;
            }
        }
    }
}



