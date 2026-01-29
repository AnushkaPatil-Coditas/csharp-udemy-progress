using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        Basics obj = new Basics();
       

        int menuChoice = -1;
        do
        {
            Console.WriteLine();
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Basics: ");
            Console.WriteLine("2. Assignment Menu: ");
            Console.WriteLine("3. Bank Project:");
            Console.WriteLine("0. Exit:");

            Console.WriteLine("Enter your Choice: ");

            menuChoice = int.Parse(Console.ReadLine());

            switch(menuChoice)
            {
                case 1: 
                    Basics.DisplayVar(obj);
                    Basics.ConsoleOperations();
                    Basics.Operators();
                    break;
                case 2:
                    Assignments.Menu();
                    break;             
                case 3:
                    BankApp.BankApplication();
                    break;
                default:
                    Console.WriteLine("Invalid option, Thank you!");
                    break;
            }          

        } while (menuChoice != 0);
        

    }


}




