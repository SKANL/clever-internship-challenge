using DesafioClever.Challenges;

namespace DesafioClever.Tests.Unit;

public class PalindromeChallengeTests
{
    [Theory]
    [Trait("Category", "Unit")]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("aa")]
    [InlineData("aabaa")]
    [InlineData("salas")]
    public void IsPalindrome_ReturnsTrueForPalindromes(string input)
    {
        var result = PalindromeChallenge.IsPalindrome(input);

        Assert.True(result);
    }

    [Theory]
    [Trait("Category", "Unit")]
    [InlineData("ab")]
    [InlineData("abac")]
    [InlineData("Salas")]
    [InlineData("salas ")]
    [InlineData("12341")]
    public void IsPalindrome_ReturnsFalseForNonPalindromes(string input)
    {
        var result = PalindromeChallenge.IsPalindrome(input);

        Assert.False(result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void IsPalindrome_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => PalindromeChallenge.IsPalindrome(null!));
    }
}
