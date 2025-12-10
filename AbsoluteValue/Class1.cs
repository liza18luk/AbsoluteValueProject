namespace AbsoluteValue;

public static class MathUtils
{
    public static int Abs(int value)
    {
        return value >= 0 ? value : -value;
    }

    public static double Abs(double value)
    {
        return value >= 0 ? value : -value;
    }
}
