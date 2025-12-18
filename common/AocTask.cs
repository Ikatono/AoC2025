namespace Common;

public interface IAocTask
{
    Task<long> ExecuteA(FileInfo file);
    Task<long> ExecuteB(FileInfo file);
}