using System;
using System.Collections.Generic;
using System.Text;

namespace NetStringUtilsApp
{
    static class StringUtils
    {
        public static string Reverse(string str)
        {
            char[] strChars = str.ToCharArray();

            int length = strChars.Length;
            for(int i = 0; i < length / 2; i++)
            {
                char ch = strChars[i];
                strChars[i] = strChars[length - i - 1];
                strChars[length - i - 1] = ch;
            }

            return new string(strChars);
        }

        public static bool IsPalindrome(string str)
        {
            for (int i = 0; i < str.Length / 2; i++)
                if (str[i] != str[str.Length - i - 1])
                    return false;
            return true;
            //string reverse = Reverse(str);
            //return str == reverse;
        }
    }
}
