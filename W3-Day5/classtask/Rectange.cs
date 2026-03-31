namespace classtask;

public class Rectange : Shape
{
    public double Width {get; set;}
    public double Height {get; set;}

    public double Length {get; set;}

    public Rectange(double width , double height , double length)
    {
        Width = width;
        Height = height;
        Length = length;
    }

    public override double CalculateArea()
    {
        return Width * Height;
    }

    public override double CalculateVolume()
    {
        return Length * Width * Height;
    }

}


