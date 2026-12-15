namespace RcX.Core.Interfaces
{
    /// <summary>
    /// Base lifecycle contract for modular platform services registered during bootstrap.
    /// </summary>
    public interface IService
    {
        void Initialize();
        void Shutdown();
    }
}
