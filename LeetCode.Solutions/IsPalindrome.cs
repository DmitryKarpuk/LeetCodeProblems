namespace LeetCode.Solutions;

public class IsPalindrome
{
    public static bool Solve(int number)
    {
        
        if ( number < 0) return false;
        string textNumber = number.ToString();
        int length = textNumber.Length;
        if ( length == 1) return true;
        for (int i = 0; i < length / 2; i++)
        {
            int digit1 = textNumber[i] - '0';
            int digit2 = textNumber[length - 1 - i] - '0';
            if (digit1 != digit2) return false;
        }    
        return true;
    } 
}
