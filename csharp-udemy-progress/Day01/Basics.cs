using System;

internal class Basics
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

    public static void DisplayVar(Basics obj)
    {
        Console.WriteLine(obj.b);
        //both the outputs on diff lines
        Console.Write(obj.c);
        Console.Write("/");
        Console.Write(obj.d);
        // printed All on the same line
        Console.WriteLine(obj.e);
        Console.WriteLine(obj.f);
        Console.WriteLine(obj.g);
        Console.WriteLine(obj.h);
        Console.WriteLine(obj.i1);
        Console.WriteLine(obj.j1);
        Console.WriteLine(obj.k);
        Console.WriteLine(obj.l);
        Console.WriteLine(obj.m);
        Console.WriteLine(obj.n);
        Console.WriteLine(obj.o);
        Console.WriteLine(obj.p);
    }

    public static void ConsoleOperations()
    {
        Console.ReadKey();
        //waits until a key is pressed
        Console.Clear();
        //clears the console after the key is pressed and displays thank you
        Console.WriteLine("Thank you");
    }

    public static void Operators()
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
}