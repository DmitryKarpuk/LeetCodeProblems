using LeetCode.Solutions;

namespace LeetCode.Tests;

public class IsPalindromeTests
{
    [Theory]
    [InlineData (252, true)]
    public void SimpleTests(int number, bool expected)
    {
        var result = IsPalindrome.Solve(number);
        Assert.Equal(expected, result);
    }

}
