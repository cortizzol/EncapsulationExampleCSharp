using System;

// The Class Bank protects _balance from direct use
class Bank
{
    private int _balance;

    public int Balance
    {
        get { return _balance; }

        set
        {
            if (value < 0)
            {
                Console.WriteLine("You can't overdraw!");
                _balance = 0;
            }
            else
            {
                _balance = value;
                Console.WriteLine("Your current balance is " + _balance);
            }
        }
    }
}


// The Rectangle Class has two private variables,
// and they can be accessed only through the Area property

class Rectangle
{
    private int _width = 40;
    private int _height = 20;

    public int Area
    {
        get { return _width * _height; }
    }
}

// The User Class is shown by automatic separation
// and names integration

class User
{
    private string _firstname;
    private string _lastname;

    public string Name
    {
        get { return $"{_firstname} {_lastname}"; }

        set
        {
            var parts = value.Split(' ');
            _firstname = parts[0];
            _lastname = parts.Length > 1 ? parts[1] : "";
        }
    }
}

class Program
{
    static void Main()
    {
        Bank account = new Bank();
        Rectangle triangle = new Rectangle();
        User person = new User();

        account.Balance = 22;
        person.Name = "John Doe";

        var userBalance = account.Balance;
        var area = triangle.Area;
        var human = person.Name;

        Console.WriteLine(userBalance);
        Console.WriteLine(" ");
        Console.WriteLine("Area: " + area);
        Console.WriteLine("Person: " + human);
    }
}