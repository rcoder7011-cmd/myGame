using System;

namespace RcX.Core.Interfaces
{
    /// <summary>
    /// Decoupled publish/subscribe event bus for cross-module communication.
    /// </summary>
    public interface IEventBus : IService
    {
        void Subscribe<TEvent>(Action<TEvent> handler) where TEvent : struct;
        void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : struct;
        void Publish<TEvent>(TEvent eventData) where TEvent : struct;
    }
}
