using System.Diagnostics;
using System.Threading.Tasks;

namespace Common;

public class AocTaskRunner<T> where T : IAocTask, new()
{
    public static async Task<AocTaskResults> Execute(string[] args)
    {
        T task = new();
        var arguments = CommandLineArguments.Get(args);
        if (arguments.Part == CommandLineArguments.TaskPart.A)
        {
            Stopwatch watch = new();
            watch.Start();
            long res = await task.ExecuteA(arguments.InputFile);
            watch.Stop();
            return new(watch.Elapsed, res);
        }
        else if (arguments.Part == CommandLineArguments.TaskPart.B)
        {
            Stopwatch watch = new();
            watch.Start();
            long res = await task.ExecuteB(arguments.InputFile);
            watch.Stop();
            return new(watch.Elapsed, res);
        }
        else
        {
            throw new ArgumentException("Invalid task part");
        }
    }
}

public record AocTaskResults(TimeSpan RunTime, long Result);