using System;
using System.Collections.Generic;
using UnityEngine;

namespace Scentra.PanelesVR.Core
{
    public static class ServiceRegistry
    {
        private static readonly Dictionary<Type, object> Services = new();

        public static void Register<TService>(TService service)
        {
            Services[typeof(TService)] = service;
        }

        public static bool TryGet<TService>(out TService service)
        {
            if (Services.TryGetValue(typeof(TService), out var value) && value is TService typed)
            {
                service = typed;
                return true;
            }

            service = default;
            return false;
        }

        public static void Clear()
        {
            Services.Clear();
        }

        public static bool TryGetOrResolve<TService>(out TService service) where TService : UnityEngine.Object
        {
            if (TryGet(out service) && service != null)
                return true;

            service = UnityEngine.Object.FindFirstObjectByType<TService>();
            if (service == null)
                return false;

            Register(service);
            return true;
        }

        public static TService GetOrResolve<TService>() where TService : UnityEngine.Object
        {
            return TryGetOrResolve(out TService service) ? service : null;
        }
    }
}
