namespace NPJL.Application.Scheduling
{
    public static class DefaultWorkingHours
    {
        public static TimeOnly MorningStart { get; } = new TimeOnly(8, 0);
        public static TimeOnly MorningEnd { get; } = new TimeOnly(12, 0);
        public static TimeOnly AfternoonStart { get; } = new TimeOnly(13, 0);
        public static TimeOnly AfternoonEnd { get; } = new TimeOnly(17, 0);
    }
}
