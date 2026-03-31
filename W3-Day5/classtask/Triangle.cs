namespace classtask;

public class Triangle : Shape
{

    public double Base {get; set;}
    public double Height {get; set;}
    public double Length {get; set;}

    public Triangle(double b , double height , double length)
    {
        Base = b;
        Height = height;
        Length = length;
    }
    public override double CalculateArea()
    {
       return Base * Height;
    }

    public override double CalculateVolume()
    {
        return 1/2 * Base * Height* Length;
    }

}
