using System;
abstract class Account
{
    public string AccountNumber { get; }//read-only so that once assigned cannot be changed(as acc should be finexd for a person)
    public double Balance { get; set; }//balance can be changed

    protected Account(string accNo, double balance)//so that it is only accessible to this class and child class
    {
        AccountNumber = accNo;
        Balance = balance;
    }
    public void Deposit(double amount)
    {
        if (amount == 0)
        {
            Console.WriteLine("Invalid transaction! 0 Amount cannot be depositted");
        }
        else
        {
            Balance = Balance + amount;
            Console.WriteLine($"{Balance} deposited successfully!");
        }

    }
    public void Display()
    {
        Console.WriteLine("Account No : " + AccountNumber);
        Console.WriteLine("Type       : " + GetAccountType());
        Console.WriteLine("Balance    : " + Balance);
    }

    public virtual void Withdraw(double amount)
    { }

    public abstract string GetAccountType();
}
class SavingsAccount : Account
{
    public SavingsAccount(string accNo, double balance)
        : base(accNo, balance) { }

    public override string GetAccountType()
    {
        return "Savings Account";
    }
}
class FixedAccount : Account
{
    public FixedAccount(string accNo, double balance)
        : base(accNo, balance) { }

    public override void Withdraw(double amount)
    {
        Console.WriteLine("Withdrawals not allowed until maturity.");
    }

    public override string GetAccountType()
    {
        return "Fixed Account";
    }
}

class DebitSavingsAccount : Account
{
    public DebitSavingsAccount(string accNo, double balance)
        : base(accNo, balance) { }

    public override void Withdraw(double amount)
    {
        if (amount > Balance)
        {
            Console.WriteLine("Insufficient balance.");
            return;
        }

        Balance = Balance - amount;
        Console.WriteLine("Withdrawal successful.");
    }

    public override string GetAccountType()
    {
        return "Savings (Debit Enabled)";
    }
}

class NonDebitSavingsAccount : Account
{
    public NonDebitSavingsAccount(string accNo, double balance)
        : base(accNo, balance) { }

    public override void Withdraw(double amount)
    {
        Console.WriteLine("Withdrawals not allowed.");
    }

    public override string GetAccountType()
    {
        return "Savings (Non-Debit)";
    }
}





  