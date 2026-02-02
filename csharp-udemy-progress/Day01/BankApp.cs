using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Web;
using System.Xml.Linq;
internal class BankApp
{
    // Auto-implemented property
    public string Id { get; set; }

    // Auto-property with private setter readonly allowed outside
    public string Name { get; private set; }

    // Read-only property to not allow any modifications
    public string AccountNumber { get; }

    // Static list to store customers
    private static List<BankApp> customers = new List<BankApp>();

    // Default constructor
    public BankApp()
    {
        Id = "";
        Name = "";
        AccountNumber = "";
    }

    // Parameterized constructor (constructor overloading)
    public BankApp(string id, string name, string accountNumber)
    {
        this.Id = id;
        this.Name = name;
        this.AccountNumber = accountNumber;
    }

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

        ATM atm = new ATM();
        atm.Pin = 1234;

        Console.Write("Enter ATM PIN: ");
        int enteredPin = int.Parse(Console.ReadLine());

        if (!atm.ValidatePin(enteredPin))
        {
            Console.WriteLine("Invalid PIN");
            return;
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

            switch (customerMenuChoice)
            {
                case 1://add customer
                    AddCustomer();
                    break;
                case 2://delete customer
                    DeleteCustomer();
                    break;
                case 3://update customer
                    UpdateCustomer();
                    break;
                case 4://view customer
                    ViewCustomer();
                    break;
                default:
                    Console.WriteLine("Going Back! ");
                    break;

            }

        } while (customerMenuChoice != 0);
    }

    static void AddCustomer()
    {
        Console.Write("Enter the ID:- ");
        string id = Console.ReadLine();
        Console.Write("Enter Name:- ");
        string name = Console.ReadLine();
        Console.Write("Enter Account Number: -");
        string accountNumber = Console.ReadLine();

        
        BankApp customer = new BankApp(id, name, accountNumber);
        customers.Add(customer);
        Console.WriteLine("Customer Added Successfully!");
    }

    // Method overloading  AddCustomer with parameters
    private static void AddCustomer(string id, string name, string accountNumber)
    {
        BankApp customer = new BankApp(id, name, accountNumber);
        customers.Add(customer);
        Console.WriteLine("Customer Added Successfully!");
    }
    static void DeleteCustomer()
    {
        Console.Write("Enter Customer ID to delete: ");
        string id = Console.ReadLine();

        bool found = false;

        for (int i = 0; i < customers.Count; i++)
        {
            if (customers[i].Id == id)
            {
                customers.RemoveAt(i);
                Console.WriteLine("Customer Deleted Successfully!");
                found = true;
                break;
            }
            if (!found)
            {
                Console.WriteLine("Customer not found!");
            }
        }
    }
    private static void ViewCustomer()
    {
        Console.WriteLine("\n::: Customer List :::");

        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found!");
            return;
        }

        for (int i = 0; i < customers.Count; i++)
        {
            Console.WriteLine("ID: " + customers[i].Id);
            Console.WriteLine("Name: " + customers[i].Name);
            Console.WriteLine("Account Number: " + customers[i].AccountNumber);
            Console.WriteLine("---------------------------");
        }

    }

    private static void UpdateCustomer()
    {
        Console.Write("Enter Customer ID to update: ");
        string id = Console.ReadLine();

        for (int i = 0; i < customers.Count; i++)
        {
            if (customers[i].Id == id)
            {
                Console.Write("Enter new name: ");
                string newName = Console.ReadLine();

                // Updating Name (allowed) 
                customers[i].Name = newName;

                Console.WriteLine("Customer updated successfully!");
                return;
            }
        }

        Console.WriteLine("Customer not found!");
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