using System;

public class Person
{
    public string Name;
    public int Age;
}


public class PersonBuilder
{
    private Person person = new Person();

    public PersonBuilder SetName(string name)
    {
        person.Name = name;
        return this; // important (chaining)
    }

    public PersonBuilder SetAge(int age)
    {
        person.Age = age;
        return this;
    }

    public Person Build()
    {
        return person;
    }
}



class Test
{
    static void Main()
    {
        Person p = new PersonBuilder()
                        .SetName("Pial")
                        .SetAge(22)
                        .Build();

        Console.WriteLine(p.Name);
        Console.WriteLine(p.Age);
    }
}