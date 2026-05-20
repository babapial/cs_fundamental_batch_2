using System;

/*

//D -> Dependency Inversion Principle (DIP)  //high level are not depned in low level 

//violate code 


class Bulb
{
    public void TurnOn()
    {
        Console.WriteLine("Bulb ON");
    }
}

class Switch
{
    private Bulb bulb = new Bulb();

    public void Operate()
    {
        bulb.TurnOn();
    }
}

class Program
{
    static void Main()
    {
        Switch s = new Switch();

        s.Operate();
    }
}


*/



interface IDeviceSwitch{
    void TurnOn();
    void TurnOff();
}

class Bulb : IDeviceSwitch
{
    public void TurnOn()
    {
        Console.WriteLine("Bulb ON");
    }
    
    public void TurnOff(){
         Console.WriteLine("Bulb off");
    }
}

class Fan : IDeviceSwitch
{
    public void TurnOn()
    {
        Console.WriteLine("Fan ON");
    }
    public void TurnOff()
    {
        Console.WriteLine("Fan Off");
    }
}



class Switch{
    public IDeviceSwitch device;
    public Switch(IDeviceSwitch device){
        this.device = device;
    }
    
    public void start(){
        device.TurnOn();
    }
    public void stop(){
        device.TurnOff();
    }
    
}



class Program
{
    static void Main()
    {
        IDeviceSwitch d1 = new Fan();
        Switch s1 = new Switch(d1);
        s1.start();
        s1.stop();
    }
}


