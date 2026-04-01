using KilnSystem.Core.Interfaces;
using KilnSystem.Core.Models;
using KilnSystem.Core.Enums;

namespace KilnSystem.Manager;

public class ConsoleDataLogger : IDataLogger
{
    public void Log(KilnDataPoint data)
    {
        Console.WriteLine($"[TELEMETRY] {data}");
    }
}