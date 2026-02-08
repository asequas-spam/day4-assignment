using System.Globalization;
using System.Text;

namespace Lib.StringFunctions
{
    public static class StringExtensions
    {
        // 1) Number of characters
        public static int CharCount(this string s) => s?.Length ?? 0;

        // 2) Palindrome (ignores spaces/case)
        public static bool IsPalindrome(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;

            var sb = new StringBuilder();
            foreach (char c in s)
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLower(c));

            string clean = sb.ToString();
            int i = 0, j = clean.Length - 1;
            while (i < j)
            {
                if (clean[i] != clean[j]) return false;
                i++; j--;
            }
            return true;
        }

        // 3) Reverse a sentence
        public static string ReverseSentence(this string s)
        {
            if (s == null) return "";
            char[] ch = s.ToCharArray();
            Array.Reverse(ch);
            return new string(ch);
        }

        // 4) Count vowels, consonants, integers, special characters
        public static (int vowels, int consonants, int digits, int special) Analyze(this string s)
        {
            int v = 0, c = 0, d = 0, sp = 0;
            if (s == null) return (0, 0, 0, 0);

            foreach (char ch in s)
            {
                if (char.IsDigit(ch)) d++;
                else if (char.IsLetter(ch))
                {
                    char x = char.ToLower(ch);
                    if ("aeiou".Contains(x)) v++;
                    else c++;
                }
                else if (!char.IsWhiteSpace(ch)) sp++;
            }
            return (v, c, d, sp);
        }

        // 5) Upper case
        public static string ToUpperCase(this string s) => (s ?? "").ToUpper();

        // 6) Proper case
        public static string ToProperCase(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            s = s.RemoveExtraSpaces();
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s.ToLower());
        }

        // 7) Combine two sentences
        public static string CombineWith(this string s1, string s2)
        {
            return (s1 ?? "") + (s2 ?? "");
        }

        // 8) Remove extra spaces
        public static string RemoveExtraSpaces(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var parts = s.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parts);
        }

        // 9) Count words
        public static int WordCount(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            return s.RemoveExtraSpaces().Split(' ').Length;
        }

        // 10) Search substring
        public static bool ContainsSubstring(this string s, string sub)
        {
            if (s == null || sub == null) return false;
            return s.IndexOf(sub, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // 11) Count occurrences of substring (case-insensitive)
        public static int CountOccurrences(this string s, string sub)
        {
            if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(sub)) return 0;

            int count = 0;
            int idx = 0;
            while ((idx = s.IndexOf(sub, idx, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                count++;
                idx += sub.Length;
            }
            return count;
        }
    }
}
