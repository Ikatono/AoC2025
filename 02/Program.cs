using AOC02;
using Common;

var results = await AocTaskRunner<AocTask02>.Execute(args);
Console.WriteLine($"Result: {results.Result}");
Console.WriteLine($"RunTime: {results.RunTime}");