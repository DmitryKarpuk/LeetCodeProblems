using System;
using LeetCode.Solutions;

namespace LeetCode.Tests;

public class TwoSumTests
{
    [Theory]
    [InlineData (new int[] {2, 7, 11, 15}, 9)]
    [InlineData (new int[] {3,2,4}, 6)]
    [InlineData (new int[] {3,3}, 6)]
    [InlineData (new int[] {4,3,5,-3}, 0)]
    [InlineData (new int[] {4,5,7,-5}, 0)]
    public void SimpleTests(int[] nums, int target)
    {
        var result = TwoSum.Solve(nums, target);
        Assert.NotEqual(result[0], result[1]);
        Assert.Equal(2, result.Length);
        Assert.Equal(target, nums[result[0]] + nums[result[1]]);
    }
}