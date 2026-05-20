using System;

interface Ikeyboard{
    void icon();
}

class windows : Ikeyboard{
    public void icon(){
        Console.WriteLine("i am windows keyboard");
    }
}

class mac : Ikeyboard{
    public void icon(){
        Console.WriteLine("i am mac keyboard");
    }
}

interface keyboard_factory{
    Ikeyboard create_keyboard();
}

class windows_factory : keyboard_factory{
    public Ikeyboard create_keyboard(){
        return new windows();  //windows class create
    }
}
class mac_factory : keyboard_factory{
    public Ikeyboard create_keyboard(){
        return new mac();
    }
}



public class Test
{
	public static void Main()
	{
	    keyboard_factory key;
		int choice = 1;
		if(choice==1){
		    key = new windows_factory();
		}
		else{
		    key = new mac_factory();
		}
		Ikeyboard k = key.create_keyboard();
		k.icon();
	}
}
