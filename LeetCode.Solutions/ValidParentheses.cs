using System.Collections;

namespace LeetCode.Solutions;

public class ValidParentheses
{
    public static bool Solve(string s)
    {
        int closedBracesCount = 0;
        var stack = new Stack<char>();
        foreach(char brace in s)
        {
            if (stack.Count > 0)
            {
                char top =  stack.Peek();
                if((brace == '}' && top == '{') ||
                    (brace == ')' && top == '(') ||
                    (brace == ']' && top == '['))
                {
                    stack.Pop();
                    closedBracesCount ++;
                    continue;
                }
            }
            stack.Push(brace);
        }
        return closedBracesCount != 0 && stack.Count == 0 ? true : false;
    }

}
