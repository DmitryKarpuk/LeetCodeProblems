using System.Text;

namespace LeetCode.Solutions;

public class LongestCommonPrefix
{
    public static string Solve(string[] strs)
    {
        var builder = new StringBuilder(); 
        try
        {
            for(int i = 0; i < strs[0].Length; i++)
            {
                char symbol = default;
                foreach(string word in strs)
                {
                    if (symbol == '\0') 
                    {
                        symbol = word[i];
                        continue;
                    }
                    if (symbol != word[i]) return builder.ToString();
                }
                builder.Append(symbol);
            }
        }
        catch (IndexOutOfRangeException)
        {
            return builder.ToString();
        }
        return builder.ToString();
    }
}