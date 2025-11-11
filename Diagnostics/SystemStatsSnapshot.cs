#if MODULES_PROFILER
namespace ModulesFramework.Diagnostics
{
    public readonly struct SystemStatsSnapshot
    {
        public readonly string Name;
        public readonly long Calls;
        public readonly double AvgMs;
        public readonly long MinTicks, MaxTicks, LastTicks;
        public readonly double AvgTicks;
        public readonly long TotalAllocBytes, MinAllocBytes, MaxAllocBytes, LastAllocBytes;

        public SystemStatsSnapshot(string name, SystemStats s)
        {
            Name = name;
            Calls = s.Calls;
            AvgMs = s.AvgMs;
            MinTicks = (s.MinTicks == long.MaxValue) ? 0 : s.MinTicks;
            MaxTicks = s.MaxTicks;
            LastTicks = s.LastTicks;
            AvgTicks = s.AvgTicks;
            TotalAllocBytes = s.TotalAllocBytes;
            MinAllocBytes = (s.MinAllocBytes == long.MaxValue) ? 0 : s.MinAllocBytes;
            MaxAllocBytes = s.MaxAllocBytes;
            LastAllocBytes = s.LastAllocBytes;
        }
    }
}
#endif