using DesafioClever.Challenges;

namespace DesafioClever.Tests.Unit;

public class IntegerSortChallengeTests
{
    public static TheoryData<int[], int[]> Cases => new()
    {
        { [], [] },
        { [1], [1] },
        { [1, 2, 3, 4], [1, 2, 3, 4] },
        { [4, 3, 2, 1], [1, 2, 3, 4] },
        { [5, -2, 10, 0, 3, -7], [-7, -2, 0, 3, 5, 10] },
        { [3, 3, 3, 2, 2, 1], [1, 2, 2, 3, 3, 3] },
        { [int.MaxValue, 0, int.MinValue, -1, 1], [int.MinValue, -1, 0, 1, int.MaxValue] }
    };

    [Theory]
    [Trait("Category", "Unit")]
    [MemberData(nameof(Cases))]
    public void Sort_ReturnsNewAscendingArray(int[] input, int[] expected)
    {
        var inputSnapshot = input.ToArray();

        var result = IntegerSortChallenge.Sort(input);

        Assert.NotSame(input, result);
        Assert.Equal(inputSnapshot, input);
        Assert.Equal(expected, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void Sort_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => IntegerSortChallenge.Sort(null!));
    }
}
