using System;

internal class Assignments
{
    public static void Menu()
    {
        int choice;
        do
        {
            Console.WriteLine("\n--- Assignments Menu ---");
            Console.WriteLine("1. Area of Circle");
            Console.WriteLine("2. Feet to CM");
            Console.WriteLine("3. Nearest 1000");
            Console.WriteLine("4. Time Conversion");
            Console.WriteLine("5. Height Category");
            Console.WriteLine("6. Largest of 3 Numbers");
            Console.WriteLine("7. Patterns");
            Console.WriteLine("0. Back");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: AreaOfCircle(); break;
                case 2: FeetToCm(); break;
                case 3: Nearest1000(); break;
                case 4: TimeConversion(); break;
                case 5: HeightCategory(); break;
                case 6: LargestNumber(); break;
                case 7: Pattern(); break;
            }
        } while (choice != 0);
    }
    //static method therefore we can access them using the class name, no need to create objects
    //implemented encapsulation:- hid the implementation and only exposed the entry point for the assignments menu.
    //implemented data abstraction too, exposed only the functionality and hid the complexity.
    //Assignment 2 : Area of Circle
    private static void AreaOfCircle()
    {
        Console.WriteLine("Enter the radius of the circle: ");
        int radius = Convert.ToInt32(Console.ReadLine());
        float area = CalculateArea(radius);
        Console.WriteLine("The area is: " + area);
    }
    private static float CalculateArea(int radius)
    {
        const float pi = 3.14159265359F;
        return pi * radius * radius;
    }

    //Assignment 3 :Feet to centimeter
    private static void FeetToCm()
    {
        Console.WriteLine("Enter feet: ");
        int feet = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter inches: ");
        int inches = Convert.ToInt32(Console.ReadLine());
        double cm = CalculateCm(feet, inches);
        Console.WriteLine($"{cm} cm");
    }
    private static double CalculateCm(int feet, int inches)
    {
        return ((feet * 12 * 2.54) + (inches * 2.54));
    }
    //Assignment 4 : Nearest 1000
    private static void Nearest1000()
    {
        Console.Write("Enter a number: ");
        string input = Console.ReadLine();
        int number = int.Parse(input);
        int result = CalculateNearest1000(number);
        Console.WriteLine("Output: " + result);


    }
    private static int CalculateNearest1000(int number)
    {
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
        return result;
    }
    //Assignment 5 - second to days, hrs, sec
    private static void TimeConversion()
    {
        Console.WriteLine("Enter seconds: ");
        int totalSeconds = int.Parse(Console.ReadLine());
        string time = CalculateTime(totalSeconds);
        Console.WriteLine(time);
    }
    private static string CalculateTime(int totalSeconds)
    {
        int days = totalSeconds / 86400;
        int hours = (totalSeconds % 86400) / 3600;
        int mins = (totalSeconds % 3600) / 60;
        int secs = totalSeconds % 60;
        string time = days + "days, " + hours + " hours, " + mins + " mins, " + secs + "secs";
        return time;
    }
        
    //Assignment 6 - height category
    private static void HeightCategory()
    {
        
        Console.WriteLine("Enter your height in inches: ");
        float height = float.Parse(Console.ReadLine());
        float heightInCm = (float)(height * 2.54);
        string category = CalculateHeight(heightInCm);
        Console.WriteLine(category);

    }
    private static string CalculateHeight(float heightInCm)
    {
        if (heightInCm < 150)
        {
            return "Dwarf";
        }
        else if (heightInCm >= 150 && heightInCm <= 165)
        {
            return"Average height";
        }
        else if (heightInCm > 165 && heightInCm <= 195)
        {
            return "Tall";
        }
        else
        {
            return "Abnormal height";
        }
    }
    //Assignment 7 - largest of 3 numbers
    private static void LargestNumber()
    {

        int num1, num2, num3, largest;
        Console.WriteLine("Enter 3 numbers:");
        num1 = int.Parse(Console.ReadLine());
        num2 = int.Parse(Console.ReadLine());
        num3 = int.Parse(Console.ReadLine());
        largest = CalculateNum(num1, num2, num3);
        Console.WriteLine(largest + " is the largest number");
    }
    private static int CalculateNum(int num1, int num2, int num3) 
    {

        if (num1 > num2)
        {
            if (num1 > num3)
            {
                return num1;
            }
        }
        else if (num2 > num3)
        {
            return num2;
        }
        else
        {
            return num3;
        }
        return 0;
    }

    private static void Pattern()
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
                Console.Write(j + " ");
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
            Console.Write(i + " ");
        }
    }
}

