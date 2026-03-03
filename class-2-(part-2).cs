//class 2

/*
discuss topic
1. class type 


*/


using System;  
using System.Collections.Generic;

public sealed class sealed_class{
    public void show(){ 
        Console.WriteLine("sealed class");
    }
}
//public class sealed_class_derived : sealed_class{} //wrong because sealed class can not be inherited

public abstract class Creature{  //abstract class
    public abstract void eat();  //abstract method
    public abstract void sleep();
    public Creature(){
        Console.WriteLine("Creature constructor");
    }
}

public class Human : Creature{
    public override void eat()
    {
        Console.WriteLine("human is eating");
        //throw new NotImplementedException();
    }
    public override void sleep(){
        Console.WriteLine("human is sleeping");
    }
}


public class person{//base class , parent class, super class
    protected string name; 
    public int age;
    protected int unique_id;
}
public class techer : person{  //derived class, child class, sub class
     // public int uid = unique_id;  //protected member can be access in derived class
     public int id;
     public string department;
     public void set_person_name(string name){
         this.name  = name;
     }
     public void show_techer_info(){
         Console.WriteLine("name : "+name);
         Console.WriteLine("age : "+age);
         Console.WriteLine("id : "+id);
         Console.WriteLine("department : "+department);
     }
}
public class student : person{  //derived class, child class, sub class
     public int roll;
     public string result;
     public void set_person_name(string name){
         this.name  = name;
     }
     public void show_student_info(){
         Console.WriteLine("name : "+name);
         Console.WriteLine("age : "+age);
         Console.WriteLine("roll : "+roll);
         Console.WriteLine("result : "+result);
     }
    
}



class Program
{
    public static void Main(string[] args)
    {  
        techer t1 = new techer();
        t1.set_person_name("sabbir");
        t1.age = 25;
        t1.id = 12345;
        t1.department = "cse";
        t1.show_techer_info();

        Console.WriteLine("------------------------------------------");

        student s1 = new student();
        //s1.name = "pial" wrong beacuse name is protected
        s1.set_person_name("pial");
        s1.age = 22;
        s1.roll = 12345;
        s1.result = "A+";
        s1.show_student_info();

        Console.WriteLine("------------------------------------------");

        //Creature c1 = new Creature();  //wrong because abstract class can not be instantiated

        Human h1 = new Human();
        h1.eat();
        h1.sleep();

        Console.WriteLine("------------------------------------------");
        sealed_class sc = new sealed_class();
        sc.show();
    }

}