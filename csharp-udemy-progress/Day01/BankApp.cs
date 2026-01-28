using System;
internal class BankApp
{
    public static void BankApplication()
    {
        //displaying the title
        Console.WriteLine("*****************KOTAK BANK*******************");
        Console.WriteLine("LogIN Page::");
        //declaring variables to store username and password
        string username = null, password = null;
        Console.WriteLine("Username: ");
        username = Console.ReadLine();
        //accept pass only when user name is given
        if (username != null)
        {
            Console.WriteLine("Password: ");
            password = Console.ReadLine();
        }
        //check username and password
        int choice = -1;
        if (username == "system" && password == "manager")
        {
            do
            {
                Console.WriteLine("\n ::: Main menu :::");
                Console.WriteLine("1.Customers");
                Console.WriteLine("2.Accounts");
                Console.WriteLine("3.Funds Transfer");
                Console.WriteLine("4.Funds Transfer Statement");
                Console.WriteLine("5.Account statement");
                Console.WriteLine("0.Exit");
                Console.Write("Enter choice: ");

                choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1://Display customers menu
                        CustomersMenu();
                        break;
                    case 2://display accounts menu
                        AccountsMenu();
                        break;
                    case 3://display funds transfer menu
                        break;
                    case 4://display funds transfer statemet
                        break;
                    case 5://display account statment menu
                        break;
                    default:
                        break;

                }

            } while (choice != 0);

        }
        else
        {
            Console.WriteLine("Invalid username or password");
        }
        //Exit
        Console.WriteLine("Thank you! Visit Again");
        Console.ReadKey();

    }
    static void CustomersMenu()
    {
        int customerMenuChoice = -1;
        do
        {
            //printig cust menu
            Console.WriteLine("\n:::Customers Menu:::");
            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. Delete Customer");
            Console.WriteLine("3. Update Customer");
            Console.WriteLine("4. View Customer");
            Console.WriteLine("0. Back to main Menu");

            //accepting the customer's choice
            Console.Write("Enter Choice: ");
            customerMenuChoice = int.Parse(Console.ReadLine());

        } while (customerMenuChoice != 0);
    }
    static void AccountsMenu()
    {
        int accountMenuChoice = -1;
        do
        {
            //printig cust menu
            Console.WriteLine("\n:::Accounts Menu:::");
            Console.WriteLine("1. Add Accounts");
            Console.WriteLine("2. Delete Accounts");
            Console.WriteLine("3. Update Accounts");
            Console.WriteLine("4. View Accounts");
            Console.WriteLine("0. Back to main Menu");

            //accepting the customer's choice
            Console.Write("Enter Choice: ");
            accountMenuChoice = int.Parse(Console.ReadLine());

        } while (accountMenuChoice != 0);
    }
}