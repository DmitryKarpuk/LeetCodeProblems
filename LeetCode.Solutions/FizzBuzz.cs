namespace LeetCode.Solutions;

public class FizzBuzz
{
    public static IList<string> Solve(int n)
    {
        var result = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            string element = i.ToString();
            element = (i % 3 == 0) ? "Fizz" : element;
            element = (i % 5 == 0) ? "Buzz" : element;
            element = (i % 3 == 0 && i % 5 == 0) ? "FizzBuzz" : element;
            result.Add(element);
        }
        return result;
    }
}
