using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test_git
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter name:");
            string names =Console.ReadLine();
            name(names);
        }
        public static void name(string names)
        {
            color();
            Console.WriteLine(names);
            Console.ResetColor();
        }
        public static void color()
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
    }
}
