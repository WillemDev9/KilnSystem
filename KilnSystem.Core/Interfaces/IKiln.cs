using KilnSystem.Core.Enums;
using KilnSystem.Core.Models;

namespace KilnSystem.Core.Interfaces;

public interface IKiln
{
    public string SerialNumber {get; set;}
    public double CurrentTemperatureInC {get; set;}
    public KilnStatus Status {get; set;}
    public SchedulePhase CurrentSchedulePhase {get; set;}
    public event Action<KilnDataPoint>? DataPointGenerated;


    public void SetKilnSchedule(Queue<ScheduleStep> schedule);
    public KilnDataPoint CreateKilnDataPoint(DateTime time);
    public Task StartAsync();
    public void OnDataPointGenerated(KilnDataPoint data);

}