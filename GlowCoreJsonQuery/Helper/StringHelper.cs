using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace GlowCoreJsonQuery.Helper
{
    public static class StringHelper
    {
        public static bool Like(string value, string pattern, bool caseSensitive)
        {
            if (value == null)
            {
                return false;
            }
            string valueCased, patternCased;
            if (caseSensitive)
            {
                valueCased = value;
                patternCased = pattern;
            }
            else
            {
                valueCased = value.ToLowerInvariant();
                patternCased = pattern.ToLowerInvariant();
            }
            return new Regex(@"\A" + new Regex(@"\.|\$|\^|\{|\[|\(|\||\)|\*|\+|\?|\\")
                .Replace(patternCased, ch => @"\" + ch)
                .Replace('_', '.')
                .Replace("%", ".*")
                + @"\z", RegexOptions.Singleline)
                .IsMatch(valueCased);
        }

        public static int Levenshtein(string s, string t)
        {
            int n = s.Length;
            int m = t.Length;

            int[,] d = new int[n + 1, m + 1];

            if (n == 0)
            {
                return m;
            }

            if (m == 0)
            {
                return n;
            }

            for (int i = 0; i <= n; d[i, 0] = i++) { }
            for (int j = 0; j <= m; d[0, j] = j++) { }

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;

                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }

            return d[n, m];

        }

        public static bool LevenshteinDistanceSmallerEqual(string a, string b, int maximum, bool caseSensitive)
        {
            if (string.IsNullOrWhiteSpace(a) && string.IsNullOrWhiteSpace(b))
            {
                return true;
            }
            else if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b))
            {
                return false;
            }

            string aCased, bCased;
            if (caseSensitive)
            {
                aCased = a;
                bCased = b;
            }
            else
            {
                aCased = a.ToLowerInvariant();
                bCased = b.ToLowerInvariant();
            }

            int distance = StringHelper.Levenshtein(aCased, bCased);

            if (distance <= maximum)
                return true;
            else
                return false;
        }

        public static string NullSafeToLower(string s)
        {
            if (s == null)
            {
                s = string.Empty;
            }
            return s.ToLower();
        }
    }
}
