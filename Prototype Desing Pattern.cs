using System;

// Prototype Interface
interface IPrototype
{
    IPrototype Clone();
}

// Concrete Class
class Car : IPrototype
{
    public string Name;
    public int Price;

    public Car(string name, int price)
    {
        Name = name;
        Price = price;
    }

    // Clone Method
    public IPrototype Clone()
    {
        // creating new object using existing object's data
        return new Car(this.Name, this.Price);
    }

    public void Show()
    {
        Console.WriteLine($"Car: {Name}, Price: {Price}");
    }
}

class Program
{
    static void Main()
    {
        // Original object
        Car car1 = new Car("BMW", 50000);

        // Clone object (Prototype pattern)
        Car car2 = (Car)car1.Clone();

        // Modify cloned object
        car2.Name = "Audi";
        car2.Price = 60000;

        // Output
        car1.Show();
        car2.Show();
    }
}