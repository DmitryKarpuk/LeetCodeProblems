using System.Collections;

namespace LeetCode.Solutions;

public class ValidParentheses
{
    public static bool Solve(string s)
    {
        var openBraces = new char[] {'{', '(', '['};
        var closeBraces = new char[] {'}', ')', ']'};
        var stack = new Stack<char>();
        foreach(char brace in s)
        {
            if (openBraces.Contains(brace)) stack.Push(brace);
            if (closeBraces.Contains(brace) && stack.Count > 0)
            {
                if(brace == '}' && stack.Peek() == '{') stack.Pop();
                if(brace == ')' && stack.Peek() == '(') stack.Pop();
                if(brace == ']' && stack.Peek() == '[') stack.Pop();
            }
        }
        return stack.Count == 0 ? true : false;
    }

}
