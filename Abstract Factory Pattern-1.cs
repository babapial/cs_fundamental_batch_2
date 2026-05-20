using System;

interface IWeapon
{
    void Use();
}

interface ICharacter
{
    void Show();
}

class Sword : IWeapon
{
    public void Use()
    {
        Console.WriteLine("Using Sword");
    }
}

class King : ICharacter
{
    public void Show()
    {
        Console.WriteLine("King Character");
    }
}

class LaserGun : IWeapon
{
    public void Use()
    {
        Console.WriteLine("Using Laser Gun");
    }
}

class Robot : ICharacter
{
    public void Show()
    {
        Console.WriteLine("Robot Character");
    }
}

interface IGameFactory
{
    IWeapon CreateWeapon();
    ICharacter CreateCharacter();
}

class MedievalFactory : IGameFactory
{
    public IWeapon CreateWeapon()
    {
        return new Sword();
    }

    public ICharacter CreateCharacter()
    {
        return new King();
    }
}

class SciFiFactory : IGameFactory
{
    public IWeapon CreateWeapon()
    {
        return new LaserGun();
    }

    public ICharacter CreateCharacter()
    {
        return new Robot();
    }
}

class Program
{
    static void Main()
    {
        IGameFactory factory;

        // ইনপুট নেওয়ার সময় string ব্যবহার করলে error হবে না
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            factory = new MedievalFactory();
        }
        else
        {
            factory = new SciFiFactory();
        }

        // সহজভাবে অবজেক্ট তৈরি ও কল করা
        IWeapon weapon = factory.CreateWeapon();
        ICharacter character = factory.CreateCharacter();

        weapon.Use();
        character.Show();
    }
}