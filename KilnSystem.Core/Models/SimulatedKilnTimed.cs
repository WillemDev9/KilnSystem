using KilnSystem.Core.Enums;
using KilnSystem.Core.Interfaces;

namespace KilnSystem.Core.Models;

public class SimulatedKilnTimed : IKiln
{
    public string SerialNumber { get; set; }
    public double CurrentTemperatureInC { get; set; }
    public KilnStatus Status { get; set; }
    public SchedulePhase CurrentSchedulePhase { get; set; }
    private Queue<ScheduleStep> _currentSchedule;

    public event Action<KilnDataPoint>? DataPointGenerated;

    // 1000 equals real time. Smaller numbers speed up time and larger numbers slow time down
    private const int KILN_DATAPOINT_GENERATION_DELAY = 1000;

    public SimulatedKilnTimed(string serialNumber)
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
    public async Task StartAsync()
    {
        DateTime simulatedTime = DateTime.Now;
        double timeStepInMinutes = KILN_DATAPOINT_GENERATION_DELAY / 1000.0 / 60;

        while(_currentSchedule.Count > 0)
        {

            ScheduleStep currentScheduleStep = _currentSchedule.Dequeue();
            CurrentSchedulePhase = currentScheduleStep.Phase;

            if(currentScheduleStep.RatePerHour <= 0)
            {
                Console.WriteLine("Rate of change is equal to or less than 0. No temperature reduction can be recorded");
            }

            double tempChange = currentScheduleStep.RatePerHour / 60 * timeStepInMinutes;
            bool stepIsComplete = false;

            while(!stepIsComplete)
            {
                await Task.Delay(KILN_DATAPOINT_GENERATION_DELAY);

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


    }
    public KilnDataPoint CreateKilnDataPoint(DateTime time)
    {
        return new KilnDataPoint(SerialNumber, CurrentTemperatureInC, CurrentSchedulePhase, Status, time);
    }


    public void OnDataPointGenerated(KilnDataPoint data)
    {
        DataPointGenerated?.Invoke(data);
    }

}