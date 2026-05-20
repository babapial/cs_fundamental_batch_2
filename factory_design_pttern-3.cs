using System;

//factory design pattern


public interface IPayment{
    void payment_by();
}

class credit : IPayment{
    public void payment_by(){
        Console.WriteLine("pay by credit");
    }
}

class bkash : IPayment{
    public void payment_by(){
        Console.WriteLine("payment by bkash");
    }
}

class cash : IPayment{
    public void payment_by(){
        Console.WriteLine("payment by cash");
    }
}

public class payment_factory{
    public static IPayment payment(string type){
        if(type=="credit") return new credit();
        else if(type=="bkash") return new bkash();
        else if(type=="cash") return new cash();
        else throw new ArgumentException("Invalid notification Type");
    }
}


class Program
{
    static void Main()
    {
        IPayment p1 = payment_factory.payment("cash");
        p1.payment_by();
        
         IPayment p2 = payment_factory.payment("bkash");
        p2.payment_by();

       
    }
}