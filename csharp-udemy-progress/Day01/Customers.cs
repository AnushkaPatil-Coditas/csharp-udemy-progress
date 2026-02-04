using System;

class Customer
{
    public string Id { get; set; }
    public string Name { get; private set; }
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

    public void Display()
    {
        Console.WriteLine("ID   : " + Id);
        Console.WriteLine("Name : " + Name);
        Account.Display();
    }
}
