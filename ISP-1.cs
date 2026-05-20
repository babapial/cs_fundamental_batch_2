using System;

/*

//ISP -> interface segregation principle 

//violate code 


interface IWorker
{
    void Work();
    void Eat();
}

class Human : IWorker
{
    public void Work()
    {
        Console.WriteLine("Human working");
    }

    public void Eat()
    {
        Console.WriteLine("Human eating");
    }
}

class Robot : IWorker
{
    public void Work()
    {
        Console.WriteLine("Robot working");
    }

    public void Eat(){}   //interface segregation
}




class Program
{
    static void Main()
    {
        IWorker worker = new Robot();

        worker.Work();

        worker.Eat();
   
        
    }
}



*/







//refactor code 

interface IWorkable
{
    void Work();
}

interface IEatable
{
    void Eat();
}

class Human : IWorkable, IEatable
{
    public void Work()
    {
        Console.WriteLine("Human working");
    }

    public void Eat()
    {
        Console.WriteLine("Human eating");
    }
}

class Robot : IWorkable
{
    public void Work()
    {
        Console.WriteLine("Robot working");
    }
}



class Program
{
    static void Main()
    {
        Human h = new Human();
        h.Work();
        h.Eat();


        Robot r = new Robot();
        r.Work();
      
        
    }
}




