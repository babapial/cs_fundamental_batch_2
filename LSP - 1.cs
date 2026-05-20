using System;


/*

//L = Liskov Substitution Principle (LSP)
//violate code 

class Bird
{
     public virtual void eat()
    {
        Console.WriteLine("Bird can eat");
    }
    
    public virtual void Fly()
    {
        Console.WriteLine("Bird is flying");
    }
}

class Penguin : Bird   //paguin behave and bird behave is not same , can not replace 
{
    public override void Fly()
    {
        Console.WriteLine("Penguin can't fly");
    }
}

class Program
{
    static void Main()
    {
        Bird b = new Penguin();
        b.Fly();
    }
}


*/




//refactor code 

class Bird
{
    public virtual void eat()
    {
        Console.WriteLine("Bird can eat");
    }
}

class Penguin : Bird   //paguin behave and bird behave is not same , can not replace 
{
    public void Fly_status()
    {
        Console.WriteLine("Penguin can't fly");
    }
}

class Sparrow : Bird
{
    public void Fly_status()
    {
        Console.WriteLine("Sparrow can fly");
    }
}

class Program
{
    static void Main()
    {
        Penguin b = new Penguin();
        b.Fly_status();
        b.eat();
    }
}