using System;
abstract class Account
{
    // Read-only auto-property
    public string AccountNumber { get; }

    protected Account(string accNo)
    {
        AccountNumber = accNo;
    }

    // Abstract method
    public abstract string GetAccountType();
}
class SavingsAccount : Account
{
    public SavingsAccount(string accNo) : base(accNo)
    {
    }

    public override string GetAccountType()
    {
        return "Savings Account";
    }
}

