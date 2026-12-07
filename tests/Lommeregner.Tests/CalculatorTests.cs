using Lommeregner;

namespace Lommeregner.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator = new();

    [Fact]
    public void Add_ToPositiveTal_ReturnererSummen()
    {
        int a = 2, b = 3;

        int resultat = _calculator.Add(a, b);

        Assert.Equal(5, resultat);
    }

    [Fact]
    public void Subtract_StortMinusLille_ReturnererDifferensen()
    {
        int resultat = _calculator.Subtract(10, 4);
        Assert.Equal(6, resultat);
    }

    [Theory]
    [InlineData(-2, 3, 1)]
    [InlineData(0, 0, 0)]
    [InlineData(-5, -5, -10)]
    public void Add_ForskelligeTal_ReturnererKorrektSum(int a, int b, int forventet)
    {
        Assert.Equal(forventet, _calculator.Add(a, b));
    }
    [Theory]
[InlineData(10, 4, 6)]
[InlineData(3, 8, -5)]
[InlineData(-2, -2, 0)]
public void Subtract_ForskelligeTal_ReturnererKorrektDifferens(int a, int b, int forventet)
{
    Assert.Equal(forventet, _calculator.Subtract(a, b));
}
}