namespace QuoteString;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

public static class StringExtensions
{
    // https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/strings/#string-escape-sequences
    private static readonly Dictionary<char, string> STD_ESC_MAP = new Dictionary<char, string>() {
        // { '\'', @"\'" },  /* not strictly needed in a double-quoted string */
        { '\"', @"\""" },
        { '\\', @"\\" },
        { '\0', @"\0" },
        { '\a', @"\a" },
        { '\b', @"\b" },
        { '\e', @"\e" },
        { '\f', @"\f" },
        { '\n', @"\n" },
        { '\r', @"\r" },
        { '\t', @"\t" },
        { '\v', @"\v" }
    };
    private static readonly HashSet<char> ALWAYS_ALLOW = new HashSet<char>() { ' ' };
    private static readonly HashSet<UnicodeCategory> FORBIDDEN = new HashSet<UnicodeCategory>() {
        UnicodeCategory.Control, UnicodeCategory.Format, UnicodeCategory.Surrogate,
        UnicodeCategory.PrivateUse, UnicodeCategory.OtherNotAssigned,
        UnicodeCategory.SpaceSeparator
    };

    extension(string s)
    {
        public string Quote()
        {
            var ret = new StringBuilder();
            ret.Append('"');
            foreach (var rune in s.EnumerateRunes())
            {
                if (rune.IsBmp)
                {
                    var ch = (char) rune.Value;
                    if (ALWAYS_ALLOW.Contains(ch))
                    {
                        ret.Append(ch);
                        continue;
                    }
                    if (STD_ESC_MAP.ContainsKey(ch))
                    {
                        ret.Append(STD_ESC_MAP[ch]);
                        continue;
                    }
                    if (FORBIDDEN.Contains(Rune.GetUnicodeCategory(rune)))
                    {
                        ret.AppendFormat("\\u{0:X4}", rune.Value);
                        continue;
                    }
                    ret.Append(ch);
                    continue;
                }
                if (FORBIDDEN.Contains(Rune.GetUnicodeCategory(rune)))
                {
                    ret.AppendFormat("\\U{0:X8}", rune.Value);
                    continue;
                }
                ret.Append(rune.ToString());
            }
            ret.Append('"');
            return ret.ToString();
        }
    }
}
