using System.Diagnostics;
using System.Numerics;
using Common;

namespace AOC03;

public class AocTask03 : IAocTask
{
    public async Task<long> ExecuteA(FileInfo file)
    {
        using StreamReader reader = new(file.OpenRead());
        long sum = 0;
        string? line = await reader.ReadLineAsync();
        while (line is not null)
        {
            ReadOnlySpan<char> span = line;
            (int firstDigit, int firstIndex) = GetGreatest(span[..^1]);
            (int secondDigit, _) = GetGreatest(span[(firstIndex + 1)..]);
            sum += firstDigit * 10 + secondDigit;

            line = await reader.ReadLineAsync();
        }
        return sum;
    }

    public async Task<long> ExecuteB(FileInfo file)
    {
        const int MAX_DEPTH = 12;

        long sum = 0;

        using StreamReader reader = new(file.OpenRead());
        string? line = await reader.ReadLineAsync();
        while (line is not null)
        {
            ReadOnlySpan<char> span = line;
            for (int depth = 0; depth < MAX_DEPTH; depth++)
            {
                (int max, int index) = GetGreatest(span[..^(MAX_DEPTH - depth - 1)]);
                sum += max * Pow(10, MAX_DEPTH - depth - 1);
                span = span[(index + 1)..];
            }

            line = await reader.ReadLineAsync();
        }
        return sum;
    }

    private static long Pow(int b, int e)
    {
        long total = 1;
        while (e-- > 0)
        {
            total *= b;
        }
        return total;
    }

    private static (int MaxValue, int Index) GetGreatest(ReadOnlySpan<char> chars)
    {
        Debug.Assert(chars.Length >= 1);
        char max = (char)('0' - 1);
        int index = -1;
        for (int i = 0; i < chars.Length; i++)
        {
            if (chars[i] > max)
            {
                max = chars[i];
                index = i;
                if (max == '9')
                    break;
            }
        }
        return (max - '0', index);
    }
}