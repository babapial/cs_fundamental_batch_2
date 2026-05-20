using System;

// Prototype Interface
interface IPrototype
{
    IPrototype Clone();
}

// Concrete Class
class Student : IPrototype
{
    public string Name;

    public Student(string name)
    {
        Name = name;
    }

    // Clone Method
    public IPrototype Clone()
    {
        return new Student(Name);
    }

    public void Show()
    {
        Console.WriteLine(Name);
    }
}

class Program
{
    static void Main()
    {
        // Original Object
        Student s1 = new Student("Pial");

        // Copy Object
        Student s2 = (Student)s1.Clone();

        s2.Name = "Hasan";

        s1.Show();
        s2.Show();
    }
}