using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ModulesFramework.Systems.Events;
using ModulesFramework.Systems.Subscribes;
using DataWorld = ModulesFramework.Data.DataWorld;
#if MODULES_PROFILER
using ModulesFramework.Diagnostics;
#endif

namespace ModulesFramework.Systems
{
    internal class SystemsGroup
    {
        private readonly Dictionary<Type, List<ISystem>> _systems = new Dictionary<Type, List<ISystem>>();

        // Type of event -> event systems
        private readonly Dictionary<Type, EventSystems> _eventSystems = new Dictionary<Type, EventSystems>();

        private static readonly Type[] _systemTypes = new Type[]
        {
            typeof(IPreInitSystem), typeof(IInitSystem), typeof(IActivateSystem), typeof(IRunSystem),
            typeof(IRunPhysicSystem), typeof(IPostRunSystem), typeof(IDeactivateSystem), typeof(IDestroySystem)
        };

        // Type of event -> list of  tuples (isActivate, subscriber)
        private readonly Dictionary<Type, List<(bool, ISubscribeSystem)>> _subscribes
            = new Dictionary<Type, List<(bool, ISubscribeSystem)>>();

#if MODULES_PROFILER
        private readonly Dictionary<ISystem, string> _sysNameRun = new(256);
        private readonly Dictionary<ISystem, string> _sysNameRunPhysic = new(256);
        private readonly Dictionary<ISystem, string> _sysNamePost = new(256);
        private readonly Dictionary<ISystem, string> _sysNamePreInit = new(128);
        private readonly Dictionary<ISystem, string> _sysNameInit = new(128);
        private readonly Dictionary<ISystem, string> _sysNameActivate = new(128);
        private readonly Dictionary<ISystem, string> _sysNameDeactivate = new(128);
        private readonly Dictionary<ISystem, string> _sysNameDestroy = new(128);
        private readonly Dictionary<ISystem, string> _sysNameSubscribeActivate = new(128);
        private readonly Dictionary<ISystem, string> _sysNameSubscribeInit = new(128);
#endif

        internal IEnumerable<Type> EventTypes => _eventSystems.Keys;
        internal IEnumerable<Type> SubscriptionTypes => _subscribes.Keys;

        internal IEnumerable<Type> AllSystems =>
            _systems.SelectMany(kvp => kvp.Value.Select(s => s.GetType()))
                .Concat(_eventSystems.SelectMany(kvp => kvp.Value.AllSystems));

        internal SystemsGroup()
        {
            foreach (var type in _systemTypes)
            {
                _systems[type] = new List<ISystem>(64);
            }
        }

        internal void PreInit(DataWorld world)
        {
            foreach (var s in _systems[typeof(IPreInitSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNamePreInit[s]))
#endif
                    {
                        ((IPreInitSystem)s).PreInit();
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        internal void Init(DataWorld world)
        {
            foreach (var s in _systems[typeof(IInitSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNameInit[s]))
#endif
                    {
                        ((IInitSystem)s).Init();
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        internal void Activate(DataWorld world)
        {
            foreach (var s in _systems[typeof(IActivateSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNameActivate[s]))
#endif
                    {
                        ((IActivateSystem)s).Activate();
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        internal void Run(DataWorld world)
        {
            foreach (var s in _systems[typeof(IRunSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNameRun[s]))
#endif
                    {
                        ((IRunSystem)s).Run();
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        internal void RunPhysic(DataWorld world)
        {
            foreach (var s in _systems[typeof(IRunPhysicSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNameRunPhysic[s]))
#endif
                    {
                        ((IRunPhysicSystem)s).RunPhysic();
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        internal void PostRun(DataWorld world)
        {
            foreach (var s in _systems[typeof(IPostRunSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNamePost[s]))
#endif
                    {
                        ((IPostRunSystem)s).PostRun();
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        internal void Deactivate(DataWorld world)
        {
            foreach (var s in _systems[typeof(IDeactivateSystem)])
            {
                try
                {
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNameDeactivate[s]))
#endif
                    {
                        ((IDeactivateSystem)s).Deactivate();
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        internal void Destroy(DataWorld world)
        {
            foreach (var s in _systems[typeof(IDestroySystem)])
            {
                try
                {
#if MODULES_DEBUG
                    world.Logger.LogDebug($"Destroy system {s.GetType().Name}", LogFilter.SystemsDestroy);
#endif
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNameDestroy[s]))
#endif
                    {
                        ((IDestroySystem)s).Destroy();
                    }
                }
                catch (Exception e)
                {
                    world.Logger.RethrowException(e);
                }
            }
        }

        internal void Add(ISystem s)
        {
            foreach (var type in _systemTypes)
            {
                if (type.IsInstanceOfType(s))
                    _systems[type].Add(s);
            }

#if MODULES_PROFILER
            var baseName = s.GetType().Name;

            if (s is IRunSystem)
                _sysNameRun[s] = $"Systems/Run/{baseName}";
            if (s is IRunPhysicSystem)
                _sysNameRunPhysic[s] = $"Systems/RunPhysic/{baseName}";
            if (s is IPostRunSystem)
                _sysNamePost[s] = $"Systems/Post/{baseName}";
            if (s is IPreInitSystem)
                _sysNamePreInit[s] = $"Systems/PreInit/{baseName}";
            if (s is IInitSystem)
                _sysNameInit[s] = $"Systems/Init/{baseName}";
            if (s is IActivateSystem)
                _sysNameActivate[s] = $"Systems/Activate/{baseName}";
            if (s is IDeactivateSystem)
                _sysNameDeactivate[s] = $"Systems/Deactivate/{baseName}";
            if (s is IDestroySystem)
                _sysNameDestroy[s] = $"Systems/Destroy/{baseName}";
            if (s is ISubscribeActivateSystem)
                _sysNameSubscribeActivate[s] = $"Subscriptions/Activate/{baseName}";
            if (s is ISubscribeInitSystem)
                _sysNameSubscribeInit[s] = $"Subscriptions/Init/{baseName}";
#endif

            CheckEvents(s);
            CheckSubscriptions(s);
        }

        private void CheckEvents(ISystem s)
        {
            if (s is not IEventSystem eventSystem)
                return;

            var interfaces = eventSystem.GetType().GetInterfaces();
            foreach (var type in interfaces)
            {
                if (!type.IsGenericType)
                    continue;
                var isRun = type.GetInterface(nameof(IRunEventSystem)) != null;
                var isPostRun = type.GetInterface(nameof(IPostRunEventSystem)) != null;
                var isFrameEnd = type.GetInterface(nameof(IFrameEndEventSystem)) != null;
                if (isRun || isPostRun || isFrameEnd)
                {
                    var eventType = type.GetGenericArguments()[0];
                    _eventSystems.TryAdd(eventType, new EventSystems());

                    if (isRun)
                        _eventSystems[eventType].AddRunEventSystem(eventSystem);

                    if (isPostRun)
                        _eventSystems[eventType].AddPostRunEventSystem(eventSystem);

                    if (isFrameEnd)
                        _eventSystems[eventType].AddFrameEndEventSystem(eventSystem);
                }
            }
        }

        private void CheckSubscriptions(ISystem system)
        {
            if (system is not ISubscribeSystem subscribeSystem)
                return;

            var interfaces = subscribeSystem.GetType().GetInterfaces();
            foreach (var type in interfaces)
            {
                if (!type.IsGenericType)
                    continue;
                var isSubInit = type.GetInterface(nameof(ISubscribeInitSystem)) != null;
                var isSubActivate = type.GetInterface(nameof(ISubscribeActivateSystem)) != null;

                if (!isSubInit && !isSubActivate)
                    continue;

                var eventType = type.GetGenericArguments()[0];
                if (_subscribes.TryGetValue(eventType, out var systems))
                {
                    systems.Add((isSubActivate, subscribeSystem));
                    continue;
                }

                systems = new List<(bool, ISubscribeSystem)>
                {
                    (isSubActivate, subscribeSystem)
                };
                _subscribes[eventType] = systems;
            }
        }

        internal void HandleEvent<T>(T ev, Type eventSystemType, DataWorld world) where T : struct
        {
            var eventType = typeof(T);
            if (!_eventSystems.TryGetValue(eventType, out var systems))
                return;

            systems.HandleEvent(ev, eventSystemType, world);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ProceedSubscriptions<T>(T ev, bool isInit = false) where T : struct
        {
            if (!_subscribes.TryGetValue(typeof(T), out var subscribeSystems))
                return;

            foreach (var (isActivate, system) in subscribeSystems)
            {
                if (isActivate != !isInit)
                    continue;

                if (!isInit && system is ISubscribeActivateSystem<T> activateSystem)
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNameSubscribeActivate[system]))
#endif
                    {
                        activateSystem.HandleEvent(ev);
                    }

                if (isInit && system is ISubscribeInitSystem<T> initSystem)
#if MODULES_PROFILER
                    using (ProfilerBridge.Measure(_sysNameSubscribeInit[system]))
#endif
                    {
                        initSystem.HandleEvent(ev);
                    }
            }
        }

        internal IEnumerable<ISystem> GetSystems(Type systemType)
        {
            return _systems[systemType];
        }

        internal EventSystems GetEventSystems<T>() where T : struct
        {
            var eventType = typeof(T);
            return _eventSystems.GetValueOrDefault(eventType);
        }
    }
}