namespace classtask;

public class Cylinder : Shape
{
    public double Radius {get; set;}
    public double Height {get; set;}
    public Cylinder(double radius , double height)
    {
        Radius = radius;
        Height = height;
    }
    public override double CalculateArea()
    {
        return 2*Math.PI*Radius*(Radius+Height);
    }

    public override double CalculateVolume()
    {
        return Math.PI * Radius * Radius * Height;
    }

}
