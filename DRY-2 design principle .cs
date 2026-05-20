using System;

/*
DRY -- dont repeat yourself 

Violate code


public class program
{
    public static void Main()
    {
        Console.WriteLine("Name: fariha");
        Console.WriteLine("Password: asdf");
        Console.WriteLine("Role: Admin");
        Console.WriteLine("Name: pial");
        Console.WriteLine("Password: 123");
        Console.WriteLine("Role: employee-1");
        
        
        Console.WriteLine("Name: fariha");
        Console.WriteLine("Password: asdf");
        Console.WriteLine("Role: Admin");
        Console.WriteLine("Name: mim");
        Console.WriteLine("Password: 12");
        Console.WriteLine("Role: employee-2");
    }
}


*/


//DRY use

public class user_admin
{
    string name;
    int password;
    string role;
    
    public user_admin(string name , int password , string role){
        this.name = name;
        this.password = password;
        this.role = role;
        
    }
    public void PrintAdmin()
    {
        Console.WriteLine("Name: fariha");
        Console.WriteLine("Password: asdf");
        Console.WriteLine("Role: Admin");
    }
    public void PrintUser()
    {
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Password: {password}");
        Console.WriteLine($"Role: {role}");
    }
}

public class program
{
    public static void Main()
    {
        user_admin ua1 = new user_admin("pial",123,"employee - 1");
        ua1.PrintAdmin();
        ua1.PrintUser();
        
         Console.WriteLine("-----------------------------------------------");
        
        user_admin ua2 = new user_admin("mim",12,"employee - 2");
        ua2.PrintAdmin();
        ua2.PrintUser();
    }
}











