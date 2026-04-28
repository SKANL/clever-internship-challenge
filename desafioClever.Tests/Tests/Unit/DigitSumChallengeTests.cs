using DesafioClever.Challenges;

namespace DesafioClever.Tests.Unit;

public class DigitSumChallengeTests
{
    [Theory]
    [Trait("Category", "Unit")]
    [InlineData(0, 0)]
    [InlineData(7, 7)]
    [InlineData(12345, 15)]
    [InlineData(999, 27)]
    [InlineData(-9184501, 28)]
    [InlineData(long.MaxValue, 88)]
    [InlineData(long.MinValue, 89)]
    public void Calculate_ReturnsExpectedDigitSum(long input, int expected)
    {
        var result = DigitSumChallenge.Calculate(input);

        Assert.Equal(expected, result);
    }
}
