using System.Threading;
using System.Threading.Tasks;

namespace RcX.Core.Interfaces
{
    /// <summary>
    /// Abstraction over Unity scene loading so UI and game modules stay decoupled from SceneManager.
    /// </summary>
    public interface ISceneNavigator : IService
    {
        string CurrentSceneName { get; }
        bool IsTransitioning { get; }

        Task LoadSceneAsync(string sceneName, CancellationToken cancellationToken = default);
    }
}
