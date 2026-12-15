using RcX.Core.Interfaces;
using UnityEngine;

namespace RcX.Core.Services
{
    /// <summary>
    /// Composition root accessor initialized by AppBootstrapper.
    /// Modules resolve platform interfaces through this accessor without coupling to concrete types.
    /// </summary>
    public static class AppServices
    {
        public static IServiceRegistry Registry { get; private set; }

        public static bool IsInitialized => Registry != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Registry = null;
        }

        internal static void SetRegistry(IServiceRegistry registry)
        {
            Registry = registry;
        }

        internal static void Clear()
        {
            Registry = null;
        }
    }
}
