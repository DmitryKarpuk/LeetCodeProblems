using LeetCode.Solutions;

namespace LeetCode.Tests;

public class IsPalindromeTests
{
    [Theory]
    [InlineData (252, true)]
    [InlineData (1, true)]
    [InlineData (254, false)]
    [InlineData (2526, false)]
    [InlineData (-252, false)]
    [InlineData (0, true)]
    [InlineData (-1, false)]
    public void SimpleTests(int number, bool expected)
    {
        var result = IsPalindrome.Solve(number);
        Assert.Equal(expected, result);
    }

}
