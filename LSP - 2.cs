using System;


/*


//LSP -> Liskov Substitution Principle (LSP)


//violate code

public class ractangle{
    public int width;
    public int height;
    
    public virtual void set_width(int width){
        this.width = width;
    }
    public virtual void set_height(int height){
        this.height = height;
    }
    public void get_area(){
        int area = width*height;
        Console.WriteLine($"shape area is {area}");
    }
} 

public class square : ractangle{
    public virtual void set_width(int width){
        this.width = width;
        height = width;
    }
    public virtual void set_height(int height){
        this.height = height;
        width = height;
    }
}

public class Test
{
	public static void Main()
	{
		ractangle shape1 = new ractangle();
		shape1.set_width(10);
		shape1.set_height(5);
		shape1.get_area();
		
		ractangle shape2 = new square();
		shape2.set_width(5);
	    shape2.get_area();
	}
}


*/


//refactor codde
//LSP inplement

interface IShape
{
    int GetArea();
}

class Rectangle : IShape
{
    public int Width { get; set; }
    public int Height { get; set; }

    public int GetArea()
    {
        return Width * Height;
    }
}

class Square : IShape
{
    public int Side { get; set; }

    public int GetArea()
    {
        return Side * Side;
    }
}

class Program
{
    static void Main()
    {
        Rectangle r = new Rectangle();
        r.Width = 5;
        r.Height = 10;

        Console.WriteLine(r.GetArea());

        Square s = new Square();
        s.Side = 10;

        Console.WriteLine(s.GetArea());
    }
}