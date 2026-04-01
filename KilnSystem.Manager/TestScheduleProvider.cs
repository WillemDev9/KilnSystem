using KilnSystem.Core.Interfaces;
using KilnSystem.Core.Models;
using KilnSystem.Core.Enums;

namespace KilnSystem.Manager;

public class TestScheduleProvider: IScheduleProvider
{
    List<IKiln> _kilnList;
    public event Action<string, Queue<ScheduleStep>>? KilnScheduleCreated;

    public TestScheduleProvider(List<IKiln> kilnList)
    {
        _kilnList = kilnList;
    }

    public void Launch()
    {
        while(true)
        {
            CreateNewSchedule(ReadKilnSerialNumber());
        }
    }



    private void CreateNewSchedule(string SerialNumber)
    {
        Queue<ScheduleStep> schedule = new();

        bool scheduleComplete = false;

        do
        {
            ScheduleStep nextStep = ReadNewStep();
            schedule.Enqueue(nextStep);

            if(nextStep.Phase == SchedulePhase.Complete)
            {
                scheduleComplete = true;
            }
        }
        while(!scheduleComplete);


        KilnScheduleCreated?.Invoke( SerialNumber, schedule);

    }

    public ScheduleStep ReadNewStep()
    {
        SchedulePhase phase = ReadNewPhase();
        double targetTemp = 25;
        double ratePerHour = 60;

        if(phase == SchedulePhase.RampUp || phase == SchedulePhase.RampDown || phase == SchedulePhase.Soak)
        {
            targetTemp = ReadNewDouble("Please enter target temperature in degrees Celcius:");
            ratePerHour = ReadNewDouble("Please enter the rate per hour in degrees Celcius:");
        }

        return new ScheduleStep(phase, targetTemp, ratePerHour);
    }
    private string ReadKilnSerialNumber()
    {
        Console.Clear();

        Console.WriteLine("Select which kiln to set schedule for:\n");

        for (int i = 0; i < _kilnList.Count; i++)
        {
            Console.WriteLine($"{i+1}. {_kilnList[i].SerialNumber}");
        }

       return _kilnList[MakeSelection(0, _kilnList.Count)].SerialNumber;
    }

    private SchedulePhase ReadNewPhase()
    {
        Console.WriteLine("Which phase is the next step? Enter the number:\n");

        SchedulePhase[] phases = Enum.GetValues<SchedulePhase>();

        for (int i = 0; i < phases.Length; i++)
        {
            Console.WriteLine($"{i+1}. {phases[i]}");
        }

        return phases[MakeSelection(0, phases.Length)];

    }

    private double ReadNewDouble(string message)
    {
        Console.WriteLine(message);

        while(true)
        {
            string? input = Console.ReadLine();

            if(input == null) continue;

            if(double.TryParse(input, out double value))
            {
                Console.WriteLine($"User successfully entered {value}");
                return value;
            }

            Console.WriteLine("Please enter a numeric value");
        }
    }

    private int MakeSelection(int minValue, int maxValue)
    {
        while(true)
        {         
            string? input = Console.ReadLine();

            if(input == null) continue;

            if(int.TryParse(input, out int result))
            {
                int actualIndex = result - 1;
                if(actualIndex >= minValue && actualIndex < maxValue)
                {
                    return actualIndex;
                }
            }

            Console.WriteLine("Please enter a digit within the range!");
        }
    }

}