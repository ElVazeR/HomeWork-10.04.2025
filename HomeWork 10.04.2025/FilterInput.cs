using System;
using System.Text;

namespace HM_
{
    public static class FilterInput
    {
        public delegate string StringFilter(string input);

        public static string FilterDigits(string input)
        {
            var sb = new StringBuilder();
            foreach (char c in input)
                if (char.IsDigit(c)) sb.Append(c).Append(' ');
            return sb.ToString().Trim();
        }

        public static string FilterPunctuation(string input)
        {
            var sb = new StringBuilder();
            foreach (char c in input)
                if (char.IsPunctuation(c)) sb.Append(c).Append(' ');
            return sb.ToString().Trim();
        }

        public static string FilterRussian(string input)
        {
            var sb = new StringBuilder();
            foreach (char c in input)
                if ((c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я') || c == 'Ё' || c == 'ё')
                    sb.Append(c).Append(' ');
            return sb.ToString().Trim();
        }

        public static string FilterLatin(string input)
        {
            var sb = new StringBuilder();
            foreach (char c in input)
                if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
                    sb.Append(c).Append(' ');
            return sb.ToString().Trim();
        }
    }
}

/*
 Trim и StringDuilder были взяты из metanit
https://metanit.com/sharp/tutorial/7.2.php
https://metanit.com/sharp/tutorial/7.3.php
 */