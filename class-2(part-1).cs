//class 2

/*
discuss topic
1. what is oop , why oop
2. class -> is a blueprint of object
3. object -> is a instance of class
4. attribute , method
5. constructor
6. access modifier -> public (all over in the program can access), private (only in class), protected (iheritance class)


*/


using System;  
using System.Collections.Generic;

public class car{
    public string color; //attribute,property
    public string brand;
    public int speed;
    
    public car(){  //constructor
        Console.WriteLine("car object created auto constructor");
    }
    
    public car(string color, string brand, int speed){  //parameterized constructor
        this.color = color;
        this.brand = brand;
        this.speed = speed;
        Console.WriteLine("car object created by parameterized constructor");
    }
    
    public void drive(){ //method
        Console.WriteLine($"driving the car at speed of {speed} km/h");
    }
    public void stop(){
        Console.WriteLine("stopping the car");
    }
}



class Program
{
    public static void Main(string[] args)
    {  
        car mycar1 = new car();  //object creation
        mycar1.color = "red";
        mycar1.brand = "toyota";
        mycar1.speed = 101;
        Console.WriteLine($"car color = {mycar1.color}");
        Console.WriteLine($"car brand = {mycar1.brand}");
        mycar1.drive();
        mycar1.stop();

        Console.WriteLine("------------------------------------");

        car mycar2 = new car("blue","honda",102);
        Console.WriteLine($"car color = {mycar2.color}");
        Console.WriteLine($"car brand = {mycar2.brand}");
        mycar2.drive();
        mycar2.stop();

    }

}