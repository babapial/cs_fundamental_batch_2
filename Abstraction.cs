//Abstraction
abstract class Vehicle
{
    public string Brand { get; set; }
    public abstract void Drive();

    public void Stop()
    {
        Console.WriteLine($"This {Brand} is stopping");
    }
}

class Car : Vehicle
{
    public override void Drive()
    {
        Console.WriteLine($"This {Brand} Car is driving");
    }
}

class Bike : Vehicle
{
    public override void Drive()
    {
        Console.WriteLine($"This {Brand} Bike is driving");
    }
}


class Program
{
    public static void Main()
    {
        Vehicle myCar = new Car() { Brand = "Toyota" };
        myCar.Drive();
        myCar.Stop();
        
        Vehicle myBike  = new Bike() { Brand = "Honda" };
        myBike.Drive();
        myBike.Stop();
    }
}
