namespace RcX.Core.Interfaces
{
    /// <summary>
    /// Offline-first local persistence contract for profile, preferences, and cached game progress.
    /// </summary>
    public interface ILocalStorageService : IService
    {
        void Save<T>(string key, T data);
        bool TryLoad<T>(string key, out T data);
        bool Exists(string key);
        void Delete(string key);
    }
}
