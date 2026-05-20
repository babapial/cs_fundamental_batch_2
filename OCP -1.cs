using System;
/*


//(O) -> Open Colse Principle
// Violation Code


public class payment_service
{
    public void payment_by(string payment_type){
        if(payment_type=="cash"){
            Console.WriteLine("cash payment");
        }
        else if(payment_type=="bkash"){
            Console.WriteLine("bkash payment");
        }
        else if(payment_type=="rocket"){
            Console.WriteLine("rocket payment");
        }
        else{
             Console.WriteLine("invalid payment");
        }
    }
}

class Program
{
    static void Main()
    {
        payment_service p_s_1 = new payment_service();
        p_s_1.payment_by("cash");
        p_s_1.payment_by("bkash");
    }
}

*/







// Refactored Code

interface Ipayment{
    void payment();
}

class cash : Ipayment{
    public void payment(){
        Console.WriteLine("cash payment");
     }
}

class bkash : Ipayment{
    public void payment(){
        Console.WriteLine("bkash payment");
     }
}


class nagod : Ipayment{
    public void payment(){
        Console.WriteLine("nagod payment");
     }
}


class Program
{
    static void Main()
    {
        Ipayment p1 = new nagod();
        p1.payment();
        
        Ipayment p2 = new cash();
        p2.payment();
        
    }
}





