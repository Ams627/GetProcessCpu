using System.Diagnostics;

record ProcCpu(int Pid, string Name, double CpuPercent);

class Program
{
    static void Main()
    {
        var first = Process.GetProcesses()
            .Select(p => SafeRead(p))
            .Where(x => x is not null)
            .ToDictionary(x => x!.Value.Pid, x => x!.Value);

        Thread.Sleep(1000);

        var results = Process.GetProcesses()
            .Select(p =>
            {
                try
                {
                    int pid = p.Id;
                    string name = p.ProcessName;
                    TimeSpan cpu2 = p.TotalProcessorTime;

                    if (!first.TryGetValue(pid, out var old))
                        return null;

                    double cpuUsedMs = (cpu2 - old.CpuTime).TotalMilliseconds;
                    double cpuPercent = cpuUsedMs / 1000.0 / Environment.ProcessorCount * 100.0;

                    return new ProcCpu(pid, name, cpuPercent);
                }
                catch
                {
                    return null;
                }
            })
            .Where(x => x is not null)
            .OrderByDescending(x => x!.CpuPercent)
            .Take(20);

        foreach (var p in results)
        {
            Console.WriteLine($"{p!.CpuPercent,6:F1}%  {p.Pid,8}  {p.Name}");
        }
    }

    static (int Pid, string Name, TimeSpan CpuTime)? SafeRead(Process p)
    {
        try
        {
            return (p.Id, p.ProcessName, p.TotalProcessorTime);
        }
        catch
        {
            return null;
        }
    }
}