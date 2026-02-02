using System;

internal class ATM
{
    private int pin;
    //Write only property 
    public int Pin
    {
        set { pin = value; }
    }
    public bool ValidatePin(int enteredPin)
    {
        return pin == enteredPin;
    }
}

