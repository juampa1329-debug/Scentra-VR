using System;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Core
{
    public static class RuntimeServices
    {
        public static TrainingSessionRuntime Runtime => ServiceRegistry.GetOrResolve<TrainingSessionRuntime>();

        public static ISimulationEventBus EventBus
        {
            get
            {
                if (ServiceRegistry.TryGet<ISimulationEventBus>(out var eventBus))
                    return eventBus;

                var runtime = Runtime;
                if (runtime?.EventBus == null)
                    return null;

                ServiceRegistry.Register<ISimulationEventBus>(runtime.EventBus);
                return runtime.EventBus;
            }
        }

        public static SimulationClock Clock
        {
            get
            {
                if (ServiceRegistry.TryGet<SimulationClock>(out var clock) && clock != null)
                    return clock;

                var runtime = Runtime;
                if (runtime?.Clock == null)
                    return null;

                ServiceRegistry.Register(runtime.Clock);
                return runtime.Clock;
            }
        }

        public static TService Resolve<TService>() where TService : UnityEngine.Object
        {
            return ServiceRegistry.GetOrResolve<TService>();
        }

        public static bool TryResolve<TService>(out TService service) where TService : UnityEngine.Object
        {
            return ServiceRegistry.TryGetOrResolve(out service);
        }

        public static void Subscribe(string eventType, Action<ISimulationEvent> listener)
        {
            EventBus?.Subscribe(eventType, listener);
        }

        public static void Unsubscribe(string eventType, Action<ISimulationEvent> listener)
        {
            EventBus?.Unsubscribe(eventType, listener);
        }

        public static void Publish(ISimulationEvent evt)
        {
            EventBus?.Publish(evt);
        }
    }
}
