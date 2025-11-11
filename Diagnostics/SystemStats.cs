#if MODULES_PROFILER
using System;

namespace ModulesFramework.Diagnostics
{
    [Serializable]
    public sealed class SystemStats
    {
        public long Calls;
        public long TotalTicks;
        public long MinTicks = long.MaxValue;
        public long MaxTicks;
        public long LastTicks;

        public long TotalAllocBytes;
        public long MinAllocBytes = long.MaxValue;
        public long MaxAllocBytes;
        public long LastAllocBytes;

        private double _meanMs, _m2Ms;
        public double AvgMs => Calls > 0 ? _meanMs : 0.0;
        public double AvgTicks => AvgMs / CoreProfiler.TicksToMs;

        internal void AddSample(long ticks, long alloc)
        {
            Calls++;
            LastTicks = ticks;
            LastAllocBytes = alloc;

            TotalTicks += ticks;
            if (ticks < MinTicks) MinTicks = ticks;
            if (ticks > MaxTicks) MaxTicks = ticks;

            TotalAllocBytes += alloc;
            if (alloc < MinAllocBytes) MinAllocBytes = alloc;
            if (alloc > MaxAllocBytes) MaxAllocBytes = alloc;

            var ms = ticks * CoreProfiler.TicksToMs;
            var d = ms - _meanMs;
            _meanMs += d / Calls;
            var d2 = ms - _meanMs;
            _m2Ms += d * d2;
        }

        public void Reset()
        {
            Calls = 0;
            TotalTicks = 0;
            MinTicks = long.MaxValue;
            MaxTicks = 0;
            LastTicks = 0;

            TotalAllocBytes = 0;
            MinAllocBytes = long.MaxValue;
            MaxAllocBytes = 0;
            LastAllocBytes = 0;

            _meanMs = 0;
            _m2Ms = 0;
        }
    }
}
#endif