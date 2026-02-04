using System.Text;

namespace LeetCode.Solutions;

public class LongestCommonPrefix
{
    public string Solve(string[] strs)
    {
        var builder = new StringBuilder(); 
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
        return builder.ToString();
    }
}
// flower flow flight
