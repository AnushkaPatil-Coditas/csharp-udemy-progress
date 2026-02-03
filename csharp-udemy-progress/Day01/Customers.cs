using System;
using System.Security.Principal;
class Customer
{
    // Auto-property
    public string Id { get; set; }

    // Read-only property
    public string Name { get; private set; }

    // Each customer HAS an account
    public Account Account { get; set; }

    public Customer(string id, string name, Account account)
    {
        Id = id;
        Name = name;
        Account = account;
    }

    public void UpdateName(string newName)
    {
        Name = newName;
    }
}

