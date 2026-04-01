using KilnSystem.Core.Enums;
using KilnSystem.Core.Models;

namespace KilnSystem.Core.Interfaces;

public interface IScheduleProvider
{
    public event Action<string, Queue<ScheduleStep>> KilnScheduleCreated;
    public void Launch();
}