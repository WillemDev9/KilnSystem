using KilnSystem.Core.Enums;

namespace KilnSystem.Core.Models;

public record ScheduleStep(
    SchedulePhase Phase,
    double TargetTempInC,
    double RatePerHour
);