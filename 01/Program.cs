using AOC01;
using Common;

var results = await AocTaskRunner<AocTask01>.Execute(args);
Console.WriteLine($"Result: {results.Result}");
Console.WriteLine($"RunTime: {results.RunTime}");