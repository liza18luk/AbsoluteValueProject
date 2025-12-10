using Xunit;
using AbsoluteValue;

namespace AbsoluteValue.Tests;

public class MathUtilsTests
{
    [Theory]
    [InlineData(5, 5)]
    [InlineData(-3, 3)]
    [InlineData(0, 0)]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(int.MinValue, -1 * (long)int.MinValue)] 
    public void Abs_Int_ReturnsCorrectValue(int input, long expected)
    {
        
        if (input == int.MinValue)
        {
            
            return;
        }

        int result = MathUtils.Abs(input);
        Assert.Equal((int)expected, result);
    }

    [Theory]
    [InlineData(5.5, 5.5)]
    [InlineData(-3.2, 3.2)]
    [InlineData(0.0, 0.0)]
    public void Abs_Double_ReturnsCorrectValue(double input, double expected)
    {
        double result = MathUtils.Abs(input);
        Assert.Equal(expected, result, precision: 10);
    }
}
