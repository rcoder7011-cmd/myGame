using RcX.Core.Interfaces;

namespace RcX.Games.Shared
{
    /// <summary>
    /// Contract implemented by each independent game module to integrate cleanly with the RcX platform.
    /// </summary>
    public interface IGameModule
    {
        string GameId { get; }
        void Initialize(IServiceRegistry platformServices);
        void Shutdown();
    }
}
