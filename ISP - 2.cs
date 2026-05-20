using System;

/*

//ISP -> interface segregation principle 

//violate code 


public interface IAnimal
{
    void Eat();
    void Fly();
    void Swim();
}

public class Dog : IAnimal
{
    public void Eat()
    {
        Console.WriteLine("dog eat");
    }

    public void Swim()
    {
        Console.WriteLine("dog Swim");
    }
    
    public void Fly(){}
}

public class Bird : IAnimal
{
    public void Eat()
    {
        Console.WriteLine("bird eat");
    }

    public void Swim(){}
    public void Fly()
    {
        Console.WriteLine("Bird Fly");
    }
}


class Program
{
    static void Main()
    {
        IAnimal a1 = new Dog();

       a1.Eat();
       a1.Swim();
       a1.Fly();
       
       IAnimal a2 = new Bird();

       a2.Eat();
       a2.Swim();
       a2.Fly();
    }
}


*/





//refactor code 

public interface Ieat
{
    void Eat();
}

public interface Ifly
{
    void Fly();
}


public interface Iswim
{
    void Swim();
}

public class Dog : Ieat,Iswim
{
    public void Eat()
    {
        Console.WriteLine("dog eat");
    }

    public void Swim()
    {
        Console.WriteLine("dog Swim");
    }
}

public class Bird : Ieat,Ifly
{
    public void Eat()
    {
        Console.WriteLine("bird eat");
    }

    public void Fly()
    {
        Console.WriteLine("Bird Fly");
    }
}


class Program
{
    static void Main()
    {
       Dog a1 = new Dog();

       a1.Eat();
       a1.Swim();
      
       
       Bird a2 = new Bird();

       a2.Eat();
       a2.Fly();
        
      
        
    }
}




