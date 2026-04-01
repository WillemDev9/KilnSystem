using KilnSystem.Core.Interfaces;
using KilnSystem.Core.Models;
using KilnSystem.Core.Enums;

namespace KilnSystem.Manager;

public class Program
{
    IDataLogger _dataLogger;
    IScheduleProvider _scheduleProvider;
    KilnManager _kilnManager;

    public Program()
    {
        
        _dataLogger = new TextFileDataLogger();

        List<IKiln> kilnList = new List<IKiln>
        {
            new SimulatedKilnInstant("Billy"),
            new SimulatedKilnInstant("Sally"),
            new SimulatedKilnInstant("Voldemort"),
        };

        _scheduleProvider = new TestScheduleProvider(kilnList);
        _kilnManager = new(_dataLogger, _scheduleProvider, kilnList);
    }

    public static void Main()
    {
        Program program = new();
        program.Run();

    }
    private void Run()
    {
        _kilnManager.LaunchManager();

    }
 
}


