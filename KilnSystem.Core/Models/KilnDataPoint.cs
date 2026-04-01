using KilnSystem.Core.Enums;

namespace KilnSystem.Core.Models;

public record KilnDataPoint(
    string SerialNumber,
    double TemperatureInC,
    SchedulePhase Phase,
    KilnStatus Status,
    DateTime TimeStamp
);