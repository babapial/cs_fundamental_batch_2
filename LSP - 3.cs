using System;

/*
LSP

violate code 


 public abstract class Employee
 {
     public int Id { get; set; }
     public string Name { get; set; }
     public abstract void IsEligibleForBonus();
     public abstract decimal CalculateBonus(decimal amount);
 }

 public class PermanentEmployee : Employee
 {
     public override void IsEligibleForBonus()
     {
         Console.WriteLine("eligible to Calculate Bonus");
     }

     public override decimal CalculateBonus(decimal amount)
     {
        return (amount * 20)/100;
     }
 }
 public class TemporaryEmployee : Employee
 {
     public override void IsEligibleForBonus()
     {
         Console.WriteLine("eligible to Calculate Bonus");
     }

     public override decimal CalculateBonus(decimal amount)
     {
         return (amount * 5)/100;
     }
 }

 public class ContractualEmployee : Employee  // CalculateBonus not possible so break parent class rule
 {
     public override void IsEligibleForBonus()
     {
         Console.WriteLine("eligible to Calculate Bonus");
     }

     public override decimal CalculateBonus(decimal amount)
     {
         Console.WriteLine("not possible to CalculateBonus");
         return -1;
     }
 }
class Program
{
    static void Main()
    {
        Employee e1 = new PermanentEmployee();
        e1.IsEligibleForBonus();
        Console.WriteLine($"Bonus  = {e1.CalculateBonus(1000)}");
        
        
        Employee e2 = new TemporaryEmployee();
        e2.IsEligibleForBonus();
        Console.WriteLine($"Bonus  = {e2.CalculateBonus(5000)}");
        
        
        
    }
}


*/


//refactor code 


public interface IEmployee
{
    int Id { get; set; }
    string Name { get; set; }
    void IsEligibleForBonus();
}

public interface IEmployeeBonusEligible
{
    decimal CalculateBonus(decimal amount);
}
public class PermanentEmployee : IEmployee, IEmployeeBonusEligible
{
    public int Id { get; set; }
    public string Name { get; set; }
    public void IsEligibleForBonus()
    {
        Console.WriteLine("eligible to Calculate Bonus");
    }

    public decimal CalculateBonus(decimal amount)
    {
        return (amount * 20) / 100;
    }
}
public class TemporaryEmployee : IEmployee, IEmployeeBonusEligible
{
    public int Id { get; set; }
    public string Name { get; set; }
    public void IsEligibleForBonus()
    {
        Console.WriteLine("eligible to Calculate Bonus");
    }

    public decimal CalculateBonus(decimal amount)
    {
        return (amount * 5) / 100;
    }
}

public class ContractualEmployee : IEmployee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public void IsEligibleForBonus()
    {
        Console.WriteLine("not eligible for Bonus");
    }
}


class Program
{
    static void Main()
    {
        PermanentEmployee e1 = new PermanentEmployee();
        e1.IsEligibleForBonus();
        Console.WriteLine($"Bonus  = {e1.CalculateBonus(1000)}");
        
        
        TemporaryEmployee e2 = new TemporaryEmployee();
        e2.IsEligibleForBonus();
        Console.WriteLine($"Bonus  = {e2.CalculateBonus(5000)}");
        
        
        ContractualEmployee e3 = new ContractualEmployee();
        e3.IsEligibleForBonus();
        
        
    }
}




