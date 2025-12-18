using System.CommandLine;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.IO;

namespace Common;

public class CommandLineArguments
{
    public FileInfo InputFile { get; }
    public TaskPart Part { get; }

    internal CommandLineArguments(FileInfo inputFile, TaskPart part)
    {
        InputFile = inputFile;
        Part = part;
    }

    public static CommandLineArguments Get(string[] args)
    {
        Option<FileInfo> inputFile = new("--input", "-i")
        {
            Description = "The puzzle input",
            Required = true,
        };
        Option<TaskPart> taskPart = new("--task", "-t")
        {
            Required = true,
        };
        RootCommand root = new("Run the puzzle solution");
        root.Options.Add(inputFile);
        root.Options.Add(taskPart);
        var result = root.Parse(args);
        return new(result.GetValue<FileInfo>(inputFile), result.GetValue<TaskPart>(taskPart));
    }

    public enum TaskPart
    {
        A,
        B,
    }
}
