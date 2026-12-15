using RcX.Core.Constants;
using RcX.Core.Interfaces;
using RcX.Core.Services;
using RcX.Core.Utilities;
using UnityEngine;

namespace RcX.UI.Navigation
{
    /// <summary>
    /// Lightweight UI navigation bridge for triggering platform scene transitions from UI callbacks.
    /// </summary>
    public sealed class SceneNavigationBridge : MonoBehaviour
    {
        public void OpenMainMenu()
        {
            NavigateTo(SceneNames.MainMenu);
        }

        public void OpenGameSelection()
        {
            NavigateTo(SceneNames.GameSelection);
        }

        public async void NavigateTo(string sceneName)
        {
            if (!AppServices.IsInitialized || !AppServices.Registry.TryResolve(out ISceneNavigator navigator))
            {
                RcXLogger.Warning($"Cannot navigate to '{sceneName}': core services are not initialized. Start play mode from Bootstrap.");
                return;
            }

            await navigator.LoadSceneAsync(sceneName, destroyCancellationToken);
        }
    }
}
