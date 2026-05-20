using System;
/*
DRY -> dont repeat yourself
Violate DRY
     
public class Test
{
	public static void Main()
	{
	    int mark1 = 10;
	    if(mark1<40){
	        Console.WriteLine("fail");
	    }
	    else{
	        Console.WriteLine("pass");
	    }
	    
	    
	    int mark2 = 70;
	    if(mark2<40){
	        Console.WriteLine("fail");
	    }
	    else{
	        Console.WriteLine("pass");
	    }
	    
	    
	    int mark3 = 10;
	    if(mark3<40){
	        Console.WriteLine("fail");
	    }
	    else{
	        Console.WriteLine("pass");
	    }
	    
	}
}

*/


//DRY use 

public class Test
{
    public static void result_check(int mark){
         if(mark<40){
	        Console.WriteLine("fail");
	    }
	    else{
	        Console.WriteLine("pass");
	    }
    }
	public static void Main()
	{
	    int mark1 = 10;
	    result_check(mark1);
	    
	    int mark2 = 70;
	    result_check(mark2);
	   
	    int mark3 = 10;
	    result_check(mark3);
	}
}















