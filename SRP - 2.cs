using System;

/*

//Single responsibility Principle
// Violation Code


public class OrderService
{
    public void CreateOrder()
    {
        // Business
        Console.WriteLine("order cerate");
    }

    public void DeleteOrder()
    {
        // Business
        Console.WriteLine("order delete");
    }

    public void SaveToDatabase()
    {
        // DB Logic
        Console.WriteLine("save database");
    }

    public void SendEmail()
    {
        // Email Logic
        Console.WriteLine("email send");
        
    }
}

class Program
{
    static void Main()
    {
        OrderService o1 = new OrderService();
        o1.CreateOrder();
        o1.SendEmail();
        o1.SaveToDatabase();
        o1.DeleteOrder();
        
    }
}

*/


// Refactored Code
public class OrderService
{
    public void CreateOrder()
    {
        // Business
         Console.WriteLine("order cerate");
    }

    public void DeleteOrder()
    {
        // Business
         Console.WriteLine("order delete");
    }
}

public class OrderRepository
{
    public void SaveToDatabase()
    {
        // DB Logic
        Console.WriteLine("save database");
    }
}
public class EmailService
{
    public void SendEmail()
    {
        // Email Logic
        Console.WriteLine("email send");
    }
}

class Program
{
    static void Main()
    {
        OrderService o1 = new OrderService();
        
        OrderRepository save_data_base_1 = new OrderRepository();
        save_data_base_1.SaveToDatabase();
        
        EmailService email = new EmailService();
        email.SendEmail();
        
    }
}



