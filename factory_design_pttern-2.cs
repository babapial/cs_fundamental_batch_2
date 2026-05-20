using System;

//factory design principle


public interface IShape{
    void draw();
}

class circle : IShape{
    public void draw(){
        Console.WriteLine("draw a circle");
    }
}

class square : IShape{
    public void draw(){
        Console.WriteLine("draw a square");
    }
}

class reatacgle : IShape{
    public void draw(){
        Console.WriteLine("draw a reatacgle");
    }
}

public class shape_factory{
    public IShape shape;
    public static IShape shape_create(string type){
        if(type=="circle") return new circle();
        else if(type=="square") return new square();
        else if(type=="reatacgle") return new reatacgle();
        else throw new ArgumentException("Invalid shape type");
    }
}


class Program
{
    static void Main()
    {
        IShape shape1 = shape_factory.shape_create("circle");
        shape1.draw();
        
        IShape shape2 = shape_factory.shape_create("reatacgle");
        shape2.draw();

       
    }
}