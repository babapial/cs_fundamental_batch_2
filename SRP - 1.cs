using System;

/*
solid (s)
SRP - > Single Resposibility Principle

violate SRP
class user{
    public string name;
    //print name 
    public void print_name(){
        Console.WriteLine($"user name is -> {name}");
    }
    //send notify
    public void notify(){
        Console.WriteLine($"sending notification -> {name}");
    }
    
    //file save
    public void save(){
        Console.WriteLine($"save information -> {name}");
    }
}


public class Test
{
	public static void Main()
	{
	    user user1 = new user();
	    user1.name = "pial hasan";
	    user1.print_name();
	    user1.notify();
	    user1.save();
		
	}
}

*/

class user{
    public string name ;
}

class user_info_show{
    //print name 
    public void print_name(user user_variable){
        Console.WriteLine($"user name is -> {user_variable.name}");
    }
}

class user_notify{
    //send notify
    public void notify(user user_variable){
        Console.WriteLine($"sending notification -> {user_variable.name}");
    }
}

class user_db{
    //file save
    public void save(user user_variable){
        Console.WriteLine($"save information -> {user_variable.name}");
    }
}

public class Test
{
	public static void Main()
	{
	    user user1 = new user();
	    user1.name = "pial hasan";
	    
	    user_info_show user_info = new user_info_show();
	    user_info. print_name(user1);
	    
	    user_db save_user_info = new user_db();
	    save_user_info.save(user1);
	    
	    user_notify user_notification = new user_notify();
	    user_notification.notify(user1);
	    
		
	}
}
