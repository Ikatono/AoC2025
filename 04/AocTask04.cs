using System.Globalization;
using System.Linq.Expressions;
using System.Net;
using System.Numerics;
using Common;

namespace AOC04;

public class AocTask04 : IAocTask
{
    public async Task<long> ExecuteA(FileInfo file)
    {
        List<List<int>> grid = (await Grid.Make(file.OpenRead(), (byte)'@', (byte)'.', (byte)'\n', true)).Data;
        List<int> prev = grid[0];
        List<int> cur = grid[1];
        long sum = 0;
        for (int row = 1; row < grid.Count - 1; row++)
        {
            List<int> next = grid[row + 1];
            for (int col = 1; col < cur.Count - 1; col++)
            {
                if (cur[col] == 1 && (prev[col - 1] + prev[col] + prev[col + 1] + cur[col - 1] + cur[col + 1] + next[col - 1] + next[col] + next[col + 1] < 4)) sum++;
            }
            prev = cur;
            cur = next;
        }
        return sum;
    }

    public async Task<long> ExecuteB(FileInfo file)
    {
        List<List<int>> grid = (await Grid.Make(file.OpenRead(), (byte)'@', (byte)'.', (byte)'\n', true)).Data;
        long sum = 0;
        bool anyChanges = true;
        while (anyChanges)
        {
            anyChanges = false;
            List<int> prev = grid[0];
            List<int> cur = grid[1];
            for (int row = 1; row < grid.Count - 1; row++)
            {
                List<int> next = grid[row + 1];
                for (int col = 1; col < cur.Count - 1; col++)
                {
                    if (cur[col] == 1 && (prev[col - 1] + prev[col] + prev[col + 1] + cur[col - 1] + cur[col + 1] + next[col - 1] + next[col] + next[col + 1] < 4))
                    {
                        sum++;
                        anyChanges = true;
                        cur[col] = 0;
                    }
                }
                prev = cur;
                cur = next;
            }
        }
        return sum;
    }

    private class Grid
    {
        public byte Filled { get; }
        public byte Empty { get; }
        public byte NewLine { get; }
        public List<List<int>> Data { get; }

        private Grid(List<List<int>> data, byte filled, byte empty, byte newLine)
        {
            Data = data;
            Filled = filled;
            Empty = empty;
            NewLine = newLine;
        }

        public static async Task<Grid> Make(Stream stream, byte filled, byte empty, byte newLine, bool buffered)
        {
            try
            {
                List<int> active = buffered ? [0] : [];
                List<List<int>> all = [];
                if (buffered) all.Add([]);
                var buffer = new byte[2048];
                while (true)
                {
                    int length = await stream.ReadAsync(buffer);
                    if (length == 0)
                        break;
                    for (int i = 0; i < length; i++)
                    {
                        byte b = buffer[i];
                        if (b == filled) active.Add(1);
                        else if (b == empty) active.Add(0);
                        else if (b == newLine)
                        {
                            if (buffered) active.Add(0);
                            all.Add(active);
                            active = buffered ? [0] : [];
                        }
                    }
                }
                if (buffered)
                {
                    all[0] = new(Enumerable.Repeat(0, all[1].Count));
                    all.Add(new(all[0]));
                }
                return new(all, filled, empty, newLine);
            }
            finally
            {
                stream.Dispose();
            }
        }
    }
}