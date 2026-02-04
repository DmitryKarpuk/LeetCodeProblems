using LeetCode.Solutions;

namespace LeetCode.Tests;

public class LongestCommonPrefixTests
{
    [Theory]
    [InlineData(new string[] {"flower","flow","flight"}, "fl")]
    [InlineData(new string[] {"dog","racecar","car"}, "")]
    [InlineData(new string[] {}, "")]
    
    public void SimpleTests(string[] text, string expected)
    {
        var result = LongestCommonPrefix.Solve(text);
        Assert.Equal(expected, result);
    }
}
