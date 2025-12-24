using LeetCode.Solutions;

namespace LeetCode.Tests;

public class FizzBuzzTests
{
    [Theory]
    [InlineData (3, new string[3] {"1", "2", "Fizz"})]
    [InlineData (5, new string[5] {"1","2","Fizz","4","Buzz"})]
    [InlineData (15, new string[15] {"1","2","Fizz","4","Buzz","Fizz","7","8",
                                    "Fizz","Buzz","11","Fizz","13","14","FizzBuzz"})]
    public void SimpleTests(int n, string[] expected)
    {
        var result = FizzBuzz.Solve(n);
        Assert.Equal(expected, result);
    }
}
