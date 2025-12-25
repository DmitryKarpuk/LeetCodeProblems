using System;

namespace LeetCode.Solutions;

public class TwoSum
{
    public static int[] Solve(int[] nums, int target)
    {
        List<int> indexes = new List<int>();
        List<int> differences = new List<int>();
        for (int i = 0; i < nums.Length; i++)
        {
            int number = nums[i];
            int difference =  target - number;
            int diffIndex = differences.FindIndex(e => e == number);
            if (diffIndex == -1)
            {
                indexes.Add(i);
                differences.Add(difference);
            }
            else return new int[2] {i, diffIndex};
        }     
        return new int[2];         
    }
}
