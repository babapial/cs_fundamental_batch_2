//class 1

/*
discuss topic
1. namespace
2. print
3. data type
4. if else
5. switch
6. loop    //for, while
7. array  , sort array , reverse
8. take input  // Console.ReadLine();  
9. list
10. dictonary 


*/
using System;  //it is a namespace
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {  //static - > use without creating object use/access possible

        Console.WriteLine("Hello World 1");
        System.Console.WriteLine("Hello World 2"); //if System is missing 

        int a = 10;
        int b = 20;
        int c = Add(a, b);
        Console.WriteLine(c);

        //data type
        /*
        int d = 100;
        double e = 10.5;
        string f = "Hello";
        bool g = true;
        char ch - 'c';
        */


        //if else
        if (a > 0)
        {
            Console.WriteLine("Positive");
        }
        else if (a == 0)
        {
            Console.WriteLine("Zero");
        }
        else
        {
            Console.WriteLine("Negative");
        }

        //switch

        switch (a)
        {
            case 1:
                Console.WriteLine("One");
                break;
            case 2:
                Console.WriteLine("Two");
                break;
            default:
                Console.WriteLine("Default");
                break;
        }

        //loop
        for (int i = 0; i < 5; i++)
        {
            Console.Write(i + " ");
        }


        //while
        /*
        while(a){
          Console.WriteLine(a);
          a--
        }
        */

        int[] numbers = { 11, 2, -3, 4, -5 };

        Array.Sort(numbers);  //sort the array

        Console.WriteLine();
        foreach (var i in numbers)
        {
            Console.Write(i + " ");
        }

        Console.WriteLine();
        //string s = Console.ReadLine();  //take input
        //Console.WriteLine("input string is "+s);

        int size = Convert.ToInt32(Console.ReadLine());  //convert string to int
        Console.WriteLine("input number is " + size);

        int[,] grid = {
        {1,2,3},
        {4,5,6},
        {7,8,9},
        {-4,-5,0}
        };

        List<int> numbers2 = new List<int>();  //list
        numbers2.Add(10);
        numbers2.Add(20);
        numbers2.Add(30);
        numbers2.Add(20);
        numbers2.Remove(20);
        foreach (var i in numbers2)
        {
            Console.Write(i + " ");
        }

        Dictionary<string,int> marks = new Dictionary<string,int>();
        marks.Add("Alice", 90);
        marks.Add("Bob", 80);
        marks.Add("Charlie", 70);
        marks.Remove("Bob");
        if(!marks.ContainsKey("Bob")) Console.WriteLine("\nBob is not present");

        Console.WriteLine();
        
        foreach(var i in marks){
            Console.WriteLine(i.Key + " " + i.Value);
        }






    }

    public static int Add(int a, int b)
    {  //without static we can't use this method
        return a + b;
    }
}