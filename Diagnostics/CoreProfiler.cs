#if MODULES_PROFILER
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ModulesFramework.Diagnostics
{
    /// <summary>Ядро профайлера без Unity-зависимостей.</summary>
    public static class CoreProfiler
    {
        public static readonly double TicksToMs = 1000.0 / Stopwatch.Frequency;

        private static readonly Dictionary<string, SystemStats> _stats = new(256);
        private static readonly object _lock = new();

        /// <summary>Единая точка входа</summary>
        public static IDisposable Measure(string name)
        {
            return new CoreScope(name);
        }

        private readonly struct CoreScope : IDisposable
        {
            private readonly string _name;
            private readonly long _startTicks;
            private readonly long _startAlloc;

            public CoreScope(string name)
            {
                _name = name;
                _startTicks = Stopwatch.GetTimestamp();
#if NET_STANDARD_2_1 || NET_4_6 || UNITY_2021_1_OR_NEWER
                _startAlloc = GC.GetAllocatedBytesForCurrentThread();
#else
                _startAlloc = 0;
#endif
            }

            public void Dispose()
            {
                var elapsed = Stopwatch.GetTimestamp() - _startTicks;
                long alloc = 0;
#if NET_STANDARD_2_1 || NET_4_6 || UNITY_2021_1_OR_NEWER
                alloc = GC.GetAllocatedBytesForCurrentThread() - _startAlloc;
                if (alloc < 0)
                    alloc = 0;
#endif
                AddSample(_name, elapsed, alloc);
            }
        }

        internal static void AddSample(string name, long ticks, long alloc)
        {
            lock (_lock)
            {
                if (!_stats.TryGetValue(name, out var s))
                    _stats[name] = s = new SystemStats();
                s.AddSample(ticks, alloc);
            }
        }

        public static List<SystemStatsSnapshot> GetSnapshot()
        {
            lock (_lock)
            {
                var list = new List<SystemStatsSnapshot>(_stats.Count);
                foreach (var kv in _stats)
                    list.Add(new SystemStatsSnapshot(kv.Key, kv.Value));
                return list;
            }
        }

        public static void ResetAll()
        {
            lock (_lock)
                foreach (var s in _stats.Values)
                    s.Reset();
        }
    }
}
#endif