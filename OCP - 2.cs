using System;

/*
OCP -> open close principle
open for extention , close for modifiaction

class Notification
{
    public void Send(string type)
    {
        if (type == "email")
        {
            Console.WriteLine("Sending Email");
        }
        else if (type == "sms")
        {
            Console.WriteLine("Sending SMS");
        }
        else if (type == "push")
        {
            Console.WriteLine("Sending Push Notification");
        }
    }
}

class Program
{
    static void Main()
    {
        Notification n = new Notification();

        n.Send("email");
        n.Send("sms");
    }
}

*/



using System;

interface INotification
{
    void Send();
}

class EmailNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Sending Email");
    }
}

class SmsNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Sending SMS");
    }
}

class PushNotification : INotification
{
    public void Send()
    {
        Console.WriteLine("Sending Push Notification");
    }
}

class Program
{
    static void Main()
    {
        INotification n1 = new EmailNotification();
        n1.Send();

        INotification n2 = new SmsNotification();
        n2.Send();
    }
}







