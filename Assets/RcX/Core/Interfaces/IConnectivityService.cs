using System;

namespace RcX.Core.Interfaces
{
    /// <summary>
    /// Network availability contract enabling offline gameplay fallback and online feature gating.
    /// </summary>
    public interface IConnectivityService : IService
    {
        bool IsOnline { get; }
        event Action<bool> ConnectivityChanged;
    }
}
