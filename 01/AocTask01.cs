using System.Diagnostics;
using Common;

namespace AOC01;

public class AocTask01 : IAocTask
{
    public async Task<long> ExecuteA(FileInfo file)
    {
        int score = 0;
        int location = 50;
        using FileStream stream = new(file.FullName, FileMode.Open, FileAccess.Read);
        using StreamReader reader = new(stream);
        string? line = await reader.ReadLineAsync();
        while (!string.IsNullOrWhiteSpace(line))
        {
            int dist = int.Parse(line[1..]);
            if (line[0] == 'R')
            {
                location += dist % 100;
                if (location >= 100) location -= 100;
                if (location == 0) score += 1;
            }
            else if (line[0] == 'L')
            {
                location -= dist % 100;
                if (location < 0) location += 100;
                if (location == 0) score += 1;
            }
            line = await reader.ReadLineAsync();
        }
        return score;
    }

    public async Task<long> ExecuteB(FileInfo file)
    {
        long score = 0;
        int location = 50;
        using FileStream stream = new(file.FullName, FileMode.Open, FileAccess.Read);
        using StreamReader reader = new(stream);
        string? line = await reader.ReadLineAsync();
        while (!string.IsNullOrWhiteSpace(line))
        {
            int dist = int.Parse(line[1..]);
            Debug.Assert(dist > 0, $"Invalid Distance: {dist}, Line: {line}");
            if (line[0] == 'R')
            {
                // location += dist;
                // score += location / 100;
                // location %= 100;

                while (dist-- > 0)
                {
                    location++;
                    if (location % 100 == 0)
                        score++;
                }
            }
            else if (line[0] == 'L')
            {
                // location -= dist;
                // while (location < 0)
                // {
                //     location += 100;
                //     score++;
                // }
                // if (location == 0)
                //     score++;

                while (dist-- > 0)
                {
                    location--;
                    if (location % 100 == 0)
                        score++;
                }
            }
            else throw new ArgumentException($"Error parsing input file, Line: {line}");
            Debug.Assert(location >= 0 && location < 100, $"Location: {location}");

            line = await reader.ReadLineAsync();
        }
        return score;
    }
}