using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

class Variables
{
    sbyte a = sbyte.MaxValue;
    //max value of sbyte datatype prints ie 127
    sbyte b = 100;
    //this value is considered as Int32 type by default
    sbyte c = default(sbyte);
    //returns the default value of sbyte ie 0
    byte d = byte.MaxValue;
    //max value of data type byte is returned ie 255
    short e = short.MaxValue;
    //max value of short data type is returned ie 32767
    ushort f = ushort.MaxValue;
    //max value of short data type is returned ie 65535
    int g = int.MaxValue;
    //max value of short data type is returned ie 2147483647
    uint h = uint.MaxValue;
    //max value of short data type is returned
    long i1 = long.MaxValue;
    //max value of short data type is returned
    ulong j1 = ulong.MaxValue;
    //max value of short data type is returned
    float k = float.MaxValue;
    //max value of short data type is returned
    double l = double.MaxValue;
    //max value of short data type is returned
    decimal m = decimal.MaxValue;
    //max value of short data type is returned
    char n = 'P';
    //single char P is returned and it takes 2 bytes worth memory
    string o = "Anushka";
    // length of the string is 7 so, 7 *2 = 14 bytes are used up
    bool p = true;
    //1 bit worth of memory is used 

    static void DisplayVar(Variables var)
    {
        Console.WriteLine(var.b);
        //both the outputs on diff lines
        Console.Write(var.c);
        Console.Write("/");
        Console.Write(var.d);
        // printed All on the same line
        Console.WriteLine(var.e);
        Console.WriteLine(var.f);
        Console.WriteLine(var.g);
        Console.WriteLine(var.h);
        Console.WriteLine(var.i1);
        Console.WriteLine(var.j1);
        Console.WriteLine(var.k);
        Console.WriteLine(var.l);
        Console.WriteLine(var.m);
        Console.WriteLine(var.n);
        Console.WriteLine(var.o);
        Console.WriteLine(var.p);
    }

    static void ConsoleOperations()
    {
        Console.ReadKey();
        //waits until a key is pressed
        Console.Clear();
        //clears the console after the key is pressed and displays thank you
        Console.WriteLine("Thank you");
    }

    static void Operators()
    {
        //Operators
        //Arithmetic operators (+, -, /, %,*) used for basic addition, sub, multiplication, division and finding reainder
        //Assignment operators (=, +=, -=,*=,/=, %=) - updates values in a single consize step therefore reduciing the need for temporary storage
        //Increment/Decrement operators (++,--) :- 1) Post(returns existing value then increments/decrements it) 2) Pre(increments/decrement the value first then returns it)
        //Comparison operator( >, <, <=, >==, ==, !=)
        //Logical operators ( &, |, &&, ||, !, ^)
        // & - bitwise operator - always evaluates both the operands, works on int and bol types and returns bool/int
        // && - logical operator - only evaluates the 2nd operand if the 1st one is True, works on bool types only and returns bool.
        //Concatenation - "+" Concatinates strings together or string + int 
        //Ternary operator 
        int age = 20;
        Console.WriteLine((age <= 18) ? "Non-voter" : "Voter");
    }

    static void Assignment2_AreaOfCircle()
    {
        //Assignment 2 : Area of Circle
        const float pi = 3.14159265359F;
        Console.WriteLine("Enter the radius of the circle: ");
        int radius = Convert.ToInt32(Console.ReadLine());
        float area = pi * radius * radius;
        Console.WriteLine($"The area is: {area}");
    }

    static void Assignment3_FeetToCm()
    {
        //Assignment 3 :Feet to centimeter
        Console.WriteLine("Enter feet: ");
        int feet = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter inches: ");
        int inches = Convert.ToInt32(Console.ReadLine());
        double cm = (double)((feet * 12 * 2.54) + (inches * 2.54));
        Console.WriteLine($"{cm} cm");
    }

    static void Assignment4_Nearest1000()
    {
        //Assignment 4 : Nearest 1000
        Console.Write("Enter a number: ");
        string input = Console.ReadLine();
        int number = int.Parse(input);

        int result;
        if (number < 500)
        {
            // If less than 500, round up to 1000
            result = 1000;
        }
        else
        {
            // Get the last three digits
            int lastThree = number % 1000;

            // Get the "thousand" part (e.g., 1500 becomes 1000)
            int baseThousand = (number / 1000) * 1000;

            if (lastThree >= 500)
            {
                // Rule: If last three digits >= 500, add 1000 (round up)
                result = baseThousand + 1000;
            }
            else
            {
                // If last three digits < 500, stay at base (round down)
                result = baseThousand;
            }
        }
        Console.WriteLine("Output: " + result);
    }
    static void Assignment5_Time()
    {
        //Assignment 5 - second to days, hrs, sec
        Console.WriteLine("Enter seconds: ");
        int totalSeconds = int.Parse(Console.ReadLine());
        int days = totalSeconds / 86400;
        int hours = (totalSeconds % 86400) / 3600;
        int mins = (totalSeconds % 3600) / 60;
        int secs = totalSeconds % 60;
        Console.WriteLine($"{days} days, {hours} hours, {mins} mins, {secs} secs");
    }

    static void Assignmnet6_HeightCategory()
    {
        //Assignment 6 - height category
        Console.WriteLine("Enter your height in inches: ");
        float height = float.Parse(Console.ReadLine());
        float heightInCm = (float)(height * 2.54);
        if (height < 150)
        {
            Console.WriteLine("Dwarf");
        }
        else if (heightInCm >= 150 && heightInCm <= 165)
        {
            Console.WriteLine("Average height");
        }
        else if (heightInCm > 165 && heightInCm <= 195)
        {
            System.Console.WriteLine("Tall");
        }
        else
        {
            System.Console.WriteLine("Abnormal height");
        }
    }
    static void Assignmnet7_LargestNumber()
    {
        //Assignment 7 - largest of 3 numbers
        int num1, num2, num3;
        Console.WriteLine("Enter 3 numbers:");
        num1 = int.Parse(Console.ReadLine());
        num2 = int.Parse(Console.ReadLine());
        num3 = int.Parse(Console.ReadLine());
        if (num1 > num2)
        {
            if (num1 > num3)
            {
                Console.WriteLine($"{num1} is the largest number");
            }
        }
        else if (num2 > num3)
        {
            Console.WriteLine($"{num2} is largest number");
        }
        else
        {
            Console.WriteLine($"{num3} is largest number");
        }
    }

    static void Assignmnet8_Pattern()
    {
        /*Write a C# program to print the following output:
       1 2 3 4 7 8 9 10
       1 2 3 4 7 8 9 10
       1 2 3 4 7 8 9 10*/

        for (int i = 1; i <= 3; i++)
        {
            for (int j = 1; j <= 10; j++)
            {
                if (j == 5 || j == 6)
                {
                    continue;
                }
                Console.Write(j);
            }
            Console.WriteLine();
        }
        /*10 9 8 7 6 5 4 3 2 1
          10 9 8 7 6 5 4 3 2 1
          10 9 8 7 6 5 4 3
          10 9 8 7 6 5 4 3 2 1
          1 2 3 4 5 6 7 9 10*/

        for (int x = 1; x <= 4; x++)
        {
            for (int y = 10; y >= 1; y--)
            {
                if (x == 3)
                {
                    if (y == 2 || y == 1)
                    {
                        continue;
                    }
                }
                Console.Write(y + " ");
            }
            Console.WriteLine();
        }

        //O/P:-  1 2 3 4 5 6 7 9 10
        for (int i = 1; i <= 10; i++)
        {
            if (i == 8)
            {
                continue;
            }
            Console.Write(i);
        }
    }
    static void BankApplication()
    {
        //displaying the title
        Console.WriteLine("*****************KOTAK BANK*******************");
        Console.WriteLine("LogIN Page::");
        //declaring variables to store username and password
        string username = null, password = null;
        Console.WriteLine("Username: ");
        username = Console.ReadLine();
        //accept pass only when user name is given
        if(username != null)
        {
            Console.WriteLine("Username: ");
            password = Console.ReadLine();
        }
        //check username and password
        int choice = -1;
        if (username=="system" && password =="manager")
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

        }while(customerMenuChoice != 0);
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

    static void Main(string[] args)
    {
        Variables var = new Variables();
        int ch = -1;
        do
        {
            Console.WriteLine();
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Variables");
            Console.WriteLine("2. Console Operations:");
            Console.WriteLine("3. Ternary Operator:");
            Console.WriteLine("4. Assignment 2 - Arear of Circle:");
            Console.WriteLine("5. Assignment 3 - Feet to cm:");
            Console.WriteLine("6. Assignment 4 - Nearest 1000:");
            Console.WriteLine("7. Assignment 5 - Time:");
            Console.WriteLine("8. Assigment 6 - HeightCategory:");
            Console.WriteLine("9. Assignment 7 - Largest Number:");
            Console.WriteLine("10. Assignment 8 - Patterns:");
            Console.WriteLine("11. Bank Project:");
            Console.WriteLine("0. Exit:");

            Console.WriteLine("Enter your Choice: ");

            ch = int.Parse(Console.ReadLine());

            switch(ch)
            {
                case 1: DisplayVar(var);
                    break;
                case 2:
                    ConsoleOperations();
                    break;
                case 3:
                    Operators();
                    break;
                case 4:
                    Assignment2_AreaOfCircle();
                    break;
                case 5:
                    Assignment3_FeetToCm();
                    break;
                case 6:
                    Assignment4_Nearest1000();
                    break;
                case 7:
                    Assignment5_Time();
                    break;
                case 8:
                    Assignmnet6_HeightCategory();
                    break;
                case 9:
                    Assignmnet7_LargestNumber();
                    break;
                case 10:
                    Assignmnet8_Pattern();
                    break;
                case 11:
                    BankApplication();
                    break;
                default:
                    Console.WriteLine("Invalid optn");
                    break;
            }          

        } while (ch != 0);
        

    }


}




