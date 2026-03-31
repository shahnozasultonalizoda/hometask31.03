namespace classtask;

public class Cube : Shape
{

    public double S {get; set;}
    public Cube(double s)
    {
        S=s;
    }
    public override double CalculateArea()
    {
        return 6*S*S;
    }

    public override double CalculateVolume()
    {
        return S*S*S;
    }

}
