using System.IO.Pipelines;
using System.Reflection;
using LeetCode.Solutions;

namespace LeetCode.Tests;

public class ValidParenthesesTests
{
    [Theory]
    [InlineData("()", true)]
    [InlineData("{)", false)]
    [InlineData("()[]{}", true)]
    [InlineData("([])", true)]
    [InlineData("([)]", false)]
    [InlineData("]", false)]
    [InlineData("(){}}{", false)]
    [InlineData(")(){}", false)]
    public void SimpleTests(string data, bool expected)
    {
        var result = ValidParentheses.Solve(data);
        Assert.Equal(expected, result);
    }
}
