using KilnSystem.Core.Interfaces;
using KilnSystem.Core.Models;
using KilnSystem.Core.Enums;

namespace KilnSystem.Manager;

public class KilnManager
{
    IDataLogger _dataLogger;
    IScheduleProvider _scheduleProvider;
    List<IKiln> _kilnList;
    public KilnManager(IDataLogger logger, IScheduleProvider scheduleProvider, List<IKiln> kilnList)
    {
        _dataLogger = logger;
        _scheduleProvider = scheduleProvider;
        _kilnList = kilnList;
    }

    public void StartKilnManager()
    {
        
        foreach (var kiln in _kilnList)
        {
            kiln.DataPointGenerated += HandleKilnData;
        }

        _scheduleProvider.KilnScheduleCreated += SetKilnSchedule; 

        _scheduleProvider.Launch();
    }

    private async void SetKilnSchedule(string SerialNumber, Queue<ScheduleStep> scheduleStepList)
    {
        foreach (var kiln in _kilnList)
        {
            if(kiln.SerialNumber == SerialNumber)
            {
                _dataLogger.StartSession(SerialNumber);
                kiln.SetKilnSchedule(scheduleStepList);
                _ = kiln.StartAsync();
                return;
            }
        }
    }

    private void HandleKilnData(KilnDataPoint dataPoint)
    {
        _dataLogger.Log(dataPoint);
    }
}