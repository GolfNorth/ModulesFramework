#if MODULES_PROFILER
using System;
using System.Runtime.CompilerServices;

namespace ModulesFramework.Diagnostics
{
    /// <summary>Global hook to choose how we create scopes. No Unity dependency.</summary>
    public static class ProfilerBridge
    {
        // Set once from Unity layer; default = Core only.
        public static Func<string, IDisposable> Factory;

        /// <summary>Main entry used by SystemsGroup and others.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IDisposable Measure(string name)
        {
            var f = Factory;
            if (f != null)
                return f(name);
            return CoreProfiler.Measure(name);
        }
    }
}
#endif