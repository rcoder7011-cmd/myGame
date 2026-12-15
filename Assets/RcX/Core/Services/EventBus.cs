using System;
using System.Collections.Generic;
using RcX.Core.Interfaces;
using RcX.Core.Utilities;

namespace RcX.Core.Services
{
    /// <summary>
    /// Typed publish/subscribe event bus for decoupled communication across platform and game modules.
    /// </summary>
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, Delegate> _subscribers = new Dictionary<Type, Delegate>();
        private bool _isInitialized;

        public void Initialize()
        {
            _subscribers.Clear();
            _isInitialized = true;
        }

        public void Shutdown()
        {
            _subscribers.Clear();
            _isInitialized = false;
        }

        public void Subscribe<TEvent>(Action<TEvent> handler) where TEvent : struct
        {
            if (!_isInitialized || handler == null)
            {
                return;
            }

            Type eventType = typeof(TEvent);
            if (_subscribers.TryGetValue(eventType, out Delegate existing))
            {
                _subscribers[eventType] = Delegate.Combine(existing, handler);
            }
            else
            {
                _subscribers[eventType] = handler;
            }
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : struct
        {
            if (handler == null)
            {
                return;
            }

            Type eventType = typeof(TEvent);
            if (!_subscribers.TryGetValue(eventType, out Delegate existing))
            {
                return;
            }

            Delegate updated = Delegate.Remove(existing, handler);
            if (updated == null)
            {
                _subscribers.Remove(eventType);
            }
            else
            {
                _subscribers[eventType] = updated;
            }
        }

        public void Publish<TEvent>(TEvent eventData) where TEvent : struct
        {
            if (!_isInitialized)
            {
                return;
            }

            Type eventType = typeof(TEvent);
            if (!_subscribers.TryGetValue(eventType, out Delegate handlerDelegate))
            {
                return;
            }

            if (handlerDelegate is Action<TEvent> callback)
            {
                try
                {
                    callback.Invoke(eventData);
                }
                catch (Exception ex)
                {
                    RcXLogger.Error($"Unhandled exception in {eventType.Name} subscriber: {ex}");
                }
            }
        }
    }
}
