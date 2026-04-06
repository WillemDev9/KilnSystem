using KilnSystem.Core.Enums;
using KilnSystem.Core.Models;

namespace KilnSystem.Core.Interfaces;

public interface IDataLogger
{
    public void StartSession(string serialNumber);
    public void EndSession(string serialNumber);
    public void Log(KilnDataPoint data);
}

