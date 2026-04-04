using KilnSystem.Core.Enums;
using KilnSystem.Core.Interfaces;

namespace KilnSystem.Core.Models;

public class SimulatedKilnInstant : IKiln
{
    public string SerialNumber { get; set; }
    public double CurrentTemperatureInC { get; set; }
    public KilnStatus Status { get; set; }
    public SchedulePhase CurrentSchedulePhase { get; set; }
    private Queue<ScheduleStep> _currentSchedule;

    public event Action<KilnDataPoint>? DataPointGenerated;

    public SimulatedKilnInstant(string serialNumber)
    {
        SerialNumber = serialNumber;
        Status = KilnStatus.Online;
        CurrentSchedulePhase = SchedulePhase.Idle;
        _currentSchedule = new();
    }
    public void SetKilnSchedule(Queue<ScheduleStep> schedule)
    {
        _currentSchedule = schedule;
    }
    public Task StartAsync()
    {
        DateTime simulatedTime = DateTime.Now;
        double timeStepInMinutes = 5.0;

        
        while(_currentSchedule.Count > 0)
        {
            ScheduleStep currentScheduleStep = _currentSchedule.Dequeue();
            CurrentSchedulePhase = currentScheduleStep.Phase;

            if(currentScheduleStep.RatePerHour <= 0)
            {
                Console.WriteLine("Rate of change = 0. No temperature reduction can be recorded");
            }

            double tempChange = currentScheduleStep.RatePerHour / 60 * timeStepInMinutes;

            bool stepIsComplete = false;

            while(!stepIsComplete)
            {
                simulatedTime = simulatedTime.AddMinutes(timeStepInMinutes);
                
                switch(CurrentSchedulePhase)
                {
                    case SchedulePhase.RampUp:

                        CurrentTemperatureInC += tempChange;

                        if(CurrentTemperatureInC >= currentScheduleStep.TargetTempInC)
                        {
                            stepIsComplete = true;
                        }

                        break;
                    case SchedulePhase.RampDown:
                    case SchedulePhase.NaturalCooldown:

                        CurrentTemperatureInC -= tempChange;

                        if(CurrentTemperatureInC <= currentScheduleStep.TargetTempInC)
                        {
                            stepIsComplete = true;
                        }

                    break;
                    case SchedulePhase.Soak:
                        //Add duration check later
                        stepIsComplete = true;
                    break;
                    default:
                        stepIsComplete = true;
                    break;
                }

                OnDataPointGenerated(CreateKilnDataPoint(simulatedTime));

            }

        }

        CurrentSchedulePhase = SchedulePhase.Complete;

        return Task.CompletedTask;
    }

    public void OnDataPointGenerated(KilnDataPoint data)
    {
        DataPointGenerated?.Invoke(data);
    }

    public KilnDataPoint CreateKilnDataPoint(DateTime time)
    {
        return new KilnDataPoint(SerialNumber, CurrentTemperatureInC, CurrentSchedulePhase, Status, time);
    }
 
}