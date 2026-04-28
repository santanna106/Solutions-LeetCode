using System.Text;

namespace AddTwoNumbers;
public class LengthOfLongestSubstring
{
    public void InteratorString(string s)
    {
        int indexStringInterator = 0;
        int positionSubstringIndexInterator = 0;
        StringBuilder substringCurrent = new StringBuilder("");
        int lengthLongestSubstring = 0;
        while (indexStringInterator < s.Length)
        {
            int positionLetterOfString = substringCurrent.ToString().IndexOf(s[indexStringInterator]);
         
            if (positionLetterOfString == -1)
            {
                substringCurrent = substringCurrent.Append(s[indexStringInterator]);
                indexStringInterator++;
                if (lengthLongestSubstring < substringCurrent.Length)
                {
                    lengthLongestSubstring = substringCurrent.Length;
                }
            } else
            {
                if (lengthLongestSubstring < substringCurrent.Length)
                {
                    lengthLongestSubstring = substringCurrent.Length;
                }
                substringCurrent.Clear();
                indexStringInterator = positionSubstringIndexInterator + 1;
                positionSubstringIndexInterator++;
            } 
        }
        Console.WriteLine(lengthLongestSubstring);
    }
}
