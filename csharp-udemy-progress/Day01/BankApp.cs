using System;
using System.Collections.Generic;

internal static class BankApp
{
    private static List<Customer> customers = new List<Customer>();

    public static void Start()
    {
        Console.WriteLine("***** KOTAK BANK *****");

        Console.Write("Username: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        ATM atm = new ATM();
        atm.Pin = 1234;

        Console.Write("Enter ATM PIN: ");
        int pin = int.Parse(Console.ReadLine());

        if (!atm.ValidatePin(pin))
        {
            Console.WriteLine("Invalid PIN");
            return;
        }

        if (username != "System" || password != "Manager")
        {
            Console.WriteLine("Invalid credentials");
            return;
        }

        MainMenu();
    }

    private static void MainMenu()
    {
        int choice;
        do
        {
            Console.WriteLine("\n1. Customers");
            Console.WriteLine("2. Accounts");
            Console.WriteLine("0. Exit");
            Console.Write("Enter choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    CustomersMenu();
                    break;
                case 2:
                    AccountsMenu();
                    break;
                default:Console.WriteLine("Invalid Choice");
                    break;
            }

        } while (choice != 0);
    }

    // ---------------- CUSTOMERS ----------------

    private static void CustomersMenu()
    {
        int choice;
        do
        {
            Console.WriteLine("\nCustomers Menu");
            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. View Customers");
            Console.WriteLine("3. Update Customer");
            Console.WriteLine("4. Delete Customer");
            Console.WriteLine("0. Back");
            Console.Write("Enter choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddCustomer();
                    break;
                case 2:
                    ViewCustomers();
                    break;
                case 3:
                    UpdateCustomer();
                    break;
                case 4:
                    DeleteCustomer();
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }

        } while (choice != 0);
    }

    private static void AddCustomer()
    {
        Console.Write("Customer ID: ");
        string id = Console.ReadLine();

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Account Number: ");
        string accNo = Console.ReadLine();

        Console.WriteLine("Choose Account Type");
        Console.WriteLine("1. Savings (Debit Enabled)");
        Console.WriteLine("2. Savings (Non-Debit)");
        Console.WriteLine("3. Fixed Account");

        int type = int.Parse(Console.ReadLine());
        Account account;

        if (type == 1)
            account = new DebitSavingsAccount(accNo, 0);
        else if (type == 2)
            account = new NonDebitSavingsAccount(accNo, 0);
        else
            account = new FixedAccount(accNo, 0);

        customers.Add(new Customer(id, name, account));
        Console.WriteLine("Customer added successfully.");
    }

    private static void ViewCustomers()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found.");
            return;
        }

        for (int i = 0; i < customers.Count; i++)
        {
            customers[i].Display();
            Console.WriteLine("-------------------");
        }
    }

    private static void UpdateCustomer()
    {
        Console.Write("Enter Customer ID: ");
        string id = Console.ReadLine();

        for (int i = 0; i < customers.Count; i++)
        {
            if (customers[i].Id == id)
            {
                Console.Write("Enter new name: ");
                customers[i].UpdateName(Console.ReadLine());
                Console.WriteLine("Customer updated.");
                return;
            }
        }

        Console.WriteLine("Customer not found.");
    }

    private static void DeleteCustomer()
    {
        Console.Write("Enter Customer ID: ");
        string id = Console.ReadLine();

        for (int i = 0; i < customers.Count; i++)
        {
            if (customers[i].Id == id)
            {
                customers.RemoveAt(i);
                Console.WriteLine("Customer deleted.");
                return;
            }
        }

        Console.WriteLine("Customer not found.");
    }

    // ---------------- ACCOUNTS ----------------

    private static void AccountsMenu()
    {
        Console.Write("Enter Customer ID: ");
        string id = Console.ReadLine();

        Customer customer = null;

        for (int i = 0; i < customers.Count; i++)
        {
            if (customers[i].Id == id)
            {
                customer = customers[i];
                break;
            }
        }

        if (customer == null)
        {
            Console.WriteLine("Customer not found.");
            return;
        }

        int choice;
        do
        {
            Console.WriteLine("\nAccounts Menu");
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("0. Back");
            Console.Write("Enter choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    customer.Account.Display();
                    break;

                case 2:
                    Console.Write("Enter amount: ");
                    customer.Account.Deposit(double.Parse(Console.ReadLine()));
                    break;

                case 3:
                    Console.Write("Enter amount: ");
                    customer.Account.Withdraw(double.Parse(Console.ReadLine()));
                    break;
            }

        } while (choice != 0);
    }
}
