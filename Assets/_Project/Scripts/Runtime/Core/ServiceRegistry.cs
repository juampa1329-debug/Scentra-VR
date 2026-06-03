using System;
using System.Collections.Generic;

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
    }
}
