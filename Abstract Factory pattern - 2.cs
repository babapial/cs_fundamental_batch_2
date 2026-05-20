using System;

interface Ikeyboard
{
    void icon();
}


class windows : Ikeyboard
{
    public void icon()
    {
        Console.WriteLine("Using windows key");
    }
}

class mac : Ikeyboard
{
    public void icon()
    {
        Console.WriteLine("Using mac key");
    }
}



interface keyboardFactory
{
    Ikeyboard createKeyboard();
}

class windowsFactory : keyboardFactory{
    public Ikeyboard createKeyboard(){
        return new windows();
    }
}

class macFactory : keyboardFactory{
    public Ikeyboard createKeyboard(){
        return new mac();
    }
}




class Program
{
    static void Main()
    {
        keyboardFactory factory;

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            factory = new windowsFactory();
        }
        else
        {
            factory = new macFactory();
        }

        
        Ikeyboard k_B_1 = factory.createKeyboard();
        
        k_B_1.icon();
    }
}