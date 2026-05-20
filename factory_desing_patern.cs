public interface IVehicle
{
    void Drive();
}

public class Car : IVehicle
{
    public void Drive()
    {
        Console.WriteLine("Driving Car");
    }
}

public class Bike : IVehicle
{
    public void Drive()
    {
        Console.WriteLine("Driving Bike");
    }
}

public class VehicleFactory
{
    public static IVehicle GetVehicle(string type)
    {
        if (type == "car")
            return new Car();
        else if (type == "bike")
            return new Bike();
        else
            return null;
    }
}

using System;

class Test
{
    static void Main()
    {
        IVehicle v = VehicleFactory.GetVehicle("car");
        v.Drive();
    }
}