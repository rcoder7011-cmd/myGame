namespace RcX.Core.Interfaces
{
    /// <summary>
    /// Lightweight dependency registry decoupling consumers from concrete service implementations.
    /// </summary>
    public interface IServiceRegistry
    {
        void Register<TService>(TService instance) where TService : class;
        bool TryResolve<TService>(out TService instance) where TService : class;
        TService Resolve<TService>() where TService : class;
        bool IsRegistered<TService>() where TService : class;
    }
}
