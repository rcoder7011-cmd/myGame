using System;
using System.Collections.Generic;
using RcX.Core.Interfaces;
using RcX.Core.Utilities;

namespace RcX.Core.Services
{
    /// <summary>
    /// Lightweight dependency registry managing core platform service lifetimes.
    /// Avoids scattering singleton instances across individual managers.
    /// </summary>
    public sealed class ServiceRegistry : IServiceRegistry
    {
        private readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();
        private readonly List<IService> _managedServices = new List<IService>();

        public void Register<TService>(TService instance) where TService : class
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            Type serviceType = typeof(TService);
            if (_services.ContainsKey(serviceType))
            {
                RcXLogger.Warning($"Service {serviceType.Name} is already registered. Skipping duplicate registration.");
                return;
            }

            _services.Add(serviceType, instance);

            if (instance is IService lifecycleService && !_managedServices.Contains(lifecycleService))
            {
                lifecycleService.Initialize();
                _managedServices.Add(lifecycleService);
            }
        }

        public bool TryResolve<TService>(out TService instance) where TService : class
        {
            if (_services.TryGetValue(typeof(TService), out object registered) && registered is TService typed)
            {
                instance = typed;
                return true;
            }

            instance = null;
            return false;
        }

        public TService Resolve<TService>() where TService : class
        {
            if (TryResolve(out TService instance))
            {
                return instance;
            }

            throw new InvalidOperationException($"Service of type {typeof(TService).Name} is not registered.");
        }

        public bool IsRegistered<TService>() where TService : class
        {
            return _services.ContainsKey(typeof(TService));
        }

        /// <summary>
        /// Shuts down registered services in reverse initialization order and clears the registry.
        /// </summary>
        public void ShutdownAll()
        {
            for (int i = _managedServices.Count - 1; i >= 0; i--)
            {
                try
                {
                    _managedServices[i].Shutdown();
                }
                catch (Exception ex)
                {
                    RcXLogger.Error($"Error shutting down service {_managedServices[i].GetType().Name}: {ex.Message}");
                }
            }

            _managedServices.Clear();
            _services.Clear();
        }
    }
}
