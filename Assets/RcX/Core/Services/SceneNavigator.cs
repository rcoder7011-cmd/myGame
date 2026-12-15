using System;
using System.Threading;
using System.Threading.Tasks;
using RcX.Core.Events;
using RcX.Core.Interfaces;
using RcX.Core.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RcX.Core.Services
{
    /// <summary>
    /// Safe asynchronous scene navigation service backed by Unity SceneManager.
    /// </summary>
    public sealed class SceneNavigator : ISceneNavigator
    {
        private readonly IEventBus _eventBus;

        public string CurrentSceneName => SceneManager.GetActiveScene().name;
        public bool IsTransitioning { get; private set; }

        public SceneNavigator(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public void Initialize()
        {
            IsTransitioning = false;
        }

        public void Shutdown()
        {
            IsTransitioning = false;
        }

        public async Task LoadSceneAsync(string sceneName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                RcXLogger.Warning("SceneNavigator.LoadSceneAsync called with an empty scene name.");
                return;
            }

            if (IsTransitioning)
            {
                RcXLogger.Warning($"Ignoring scene load for '{sceneName}' while another transition is active.");
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                RcXLogger.Error($"Scene '{sceneName}' cannot be loaded. Verify it is added to Build Settings.");
                return;
            }

            IsTransitioning = true;
            _eventBus?.Publish(new SceneTransitionStartedEvent(sceneName));
            RcXLogger.Info($"Loading scene '{sceneName}'...");

            try
            {
                AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                if (loadOperation == null)
                {
                    RcXLogger.Error($"SceneManager.LoadSceneAsync returned null for '{sceneName}'.");
                    return;
                }

                while (!loadOperation.isDone)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await Task.Yield();
                }

                _eventBus?.Publish(new SceneTransitionCompletedEvent(sceneName));
                RcXLogger.Info($"Scene '{sceneName}' loaded.");
            }
            catch (OperationCanceledException)
            {
                RcXLogger.Info($"Scene load cancelled for '{sceneName}'.");
            }
            finally
            {
                IsTransitioning = false;
            }
        }
    }
}
