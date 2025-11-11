using System;
using System.Collections.Generic;
using System.Linq;
using DataWorld = ModulesFramework.Data.DataWorld;
#if MODULES_PROFILER
using ModulesFramework.Diagnostics;
#endif

namespace ModulesFramework.Systems.Events
{
    /// <summary>
    ///     Wrapper for all event systems. Runs them when event need to be handled
    /// </summary>
    internal class EventSystems
    {
        private readonly Dictionary<Type, List<IEventSystem>> _systems =
            new Dictionary<Type, List<IEventSystem>>()
            {
                {
                    typeof(IRunEventSystem), new List<IEventSystem>(64)
                },
                {
                    typeof(IPostRunEventSystem), new List<IEventSystem>(64)
                },
                {
                    typeof(IFrameEndEventSystem), new List<IEventSystem>(64)
                }
            };

#if MODULES_PROFILER
        private readonly Dictionary<ISystem, string> _sysRunEvent = new(256);
        private readonly Dictionary<ISystem, string> _sysNamePostRunEvent = new(256);
        private readonly Dictionary<ISystem, string> _sysNameFrameEndEvent = new(256);
#endif

        internal IEnumerable<Type> AllSystems => _systems.SelectMany(kvp => kvp.Value.Select(s => s.GetType()));

        internal void AddRunEventSystem(IEventSystem system)
        {
            _systems[typeof(IRunEventSystem)].Add(system);
#if MODULES_PROFILER
            _sysRunEvent[system] = $"Events/Run/{system.GetType().Name}";
#endif
        }

        internal void AddPostRunEventSystem(IEventSystem system)
        {
            _systems[typeof(IPostRunEventSystem)].Add(system);
#if MODULES_PROFILER
            _sysNamePostRunEvent[system] = $"Events/PostRun/{system.GetType().Name}";
#endif
        }

        internal void AddFrameEndEventSystem(IEventSystem system)
        {
            _systems[typeof(IFrameEndEventSystem)].Add(system);
#if MODULES_PROFILER
            _sysNameFrameEndEvent[system] = $"Events/FrameEnd/{system.GetType().Name}";
#endif
        }

        internal void HandleEvent<T>(T ev, Type eventSystemType, DataWorld world) where T : struct
        {
            if (eventSystemType == typeof(IRunEventSystem))
            {
                RunEvent(ev, world);
                return;
            }

            if (eventSystemType == typeof(IPostRunEventSystem))
            {
                PostRunEvent(ev, world);
                return;
            }

            if (eventSystemType == typeof(IFrameEndEventSystem))
            {
                FrameEndEvent(ev, world);
            }
        }

        private void RunEvent<T>(T ev, DataWorld world) where T : struct
        {
            foreach (var system in _systems[typeof(IRunEventSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysRunEvent[system]))
#endif
                    {
                        ((IRunEventSystem<T>)system).RunEvent(ev);
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        private void PostRunEvent<T>(T ev, DataWorld world) where T : struct
        {
            foreach (var system in _systems[typeof(IPostRunEventSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNamePostRunEvent[system]))
#endif
                    {
                        ((IPostRunEventSystem<T>)system).PostRunEvent(ev);
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        private void FrameEndEvent<T>(T ev, DataWorld world) where T : struct
        {
            foreach (var system in _systems[typeof(IFrameEndEventSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNameFrameEndEvent[system]))
#endif
                    {
                        ((IFrameEndEventSystem<T>)system).FrameEndEvent(ev);
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        internal void RunSystem<T, TSystem>(T ev, TSystem system) where T : struct
        {
            var type = typeof(TSystem);
            if (type == typeof(IRunEventSystem))
                ((IRunEventSystem<T>)system).RunEvent(ev);
            if (type == typeof(IPostRunEventSystem))
                ((IPostRunEventSystem<T>)system).PostRunEvent(ev);
            if (type == typeof(IFrameEndEventSystem))
                ((IFrameEndEventSystem<T>)system).FrameEndEvent(ev);

            throw new Exception($"System {type} is not a valid event system");
        }

        /// <summary>
        ///     Returns all event systems giving type TSystem
        /// </summary>
        internal IEnumerable<TSystem> GetEventSystems<TSystem>() where TSystem : IEventSystem
        {
            return _systems[typeof(TSystem)].Cast<TSystem>();
        }
    }
}