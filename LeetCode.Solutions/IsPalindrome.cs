namespace LeetCode.Solutions;

public class IsPalindrome
{
    public static bool Solve(int number)
    {
        if ( number < 0) return false;
        int len = CalcLength(number);   
        if ( len == 1) return true;
        for (int i = 1; i < len / 2; i++)
        {
            int digit1 = number / len - i;
            int digit2 = number / i;
            if (digit1 - digit2 != 0) return false;            
        }    
        return true;
    } 
// 58685
    private static int CalcLength(int number)
    {
        int count = 0;
        if (number == 0) return 1;
        else
        {
            while (number > 0)
            {
                number /= 10;
                count ++; 
            }
            return count;
        }
    }

}
