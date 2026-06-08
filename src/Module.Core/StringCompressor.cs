using System;

namespace Module.Core;

/// <summary>
/// AI Version 2: string compression implementation (AI generation #2).
/// Uses prev-character tracking with StringBuilder.Append chaining.
/// </summary>
public class StringCompressor : IStringCompressor
{
    public string Compress(string input)
    {
        if (input is null) throw new ArgumentNullException(nameof(input));
        if (input.Length == 0) return "";

        var sb = new System.Text.StringBuilder();
        char prev = input[0];
        int cnt = 1;

        for (int i = 1; i < input.Length; i++)
        {
            if (input[i] == prev)
            {
                cnt++;
            }
            else
            {
                sb.Append(prev).Append(cnt);
                prev = input[i];
                cnt = 1;
            }
        }
        sb.Append(prev).Append(cnt);
        return sb.ToString();
    }

    public string Decompress(string input)
    {
        if (input is null) throw new ArgumentNullException(nameof(input));
        if (input.Length == 0) return "";

        var sb = new System.Text.StringBuilder();
        int i = 0;

        while (i < input.Length)
        {
            char c = input[i++];
            int start = i;
            while (i < input.Length && char.IsDigit(input[i])) i++;
            int count = int.Parse(input.AsSpan(start, i - start));
            sb.Append(c, count);
        }

        return sb.ToString();
    }
}
