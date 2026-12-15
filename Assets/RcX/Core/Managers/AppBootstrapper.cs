using RcX.Core.Constants;
using RcX.Core.Events;
using RcX.Core.Interfaces;
using RcX.Core.Services;
using RcX.Core.Utilities;
using UnityEngine;

namespace RcX.Core.Managers
{
    /// <summary>
    /// Platform entry point placed in the Bootstrap scene.
    /// Initializes core services, persists across scene loads, and routes into MainMenu.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AppBootstrapper : MonoBehaviour
    {
        [Header("Startup Configuration")]
        [SerializeField] private bool _autoLoadMainMenu = true;
        [SerializeField] private int _targetFrameRate = 60;

        private static AppBootstrapper _instance;
        private ServiceRegistry _registry;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance()
        {
            _instance = null;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            ConfigureRuntimeSettings();
            InitializeCoreServices();
        }

        private async void Start()
        {
            if (_autoLoadMainMenu && _registry != null && _registry.TryResolve(out ISceneNavigator navigator))
            {
                await navigator.LoadSceneAsync(SceneNames.MainMenu, destroyCancellationToken);
            }
        }

        private void OnDestroy()
        {
            if (_instance != this)
            {
                return;
            }

            _registry?.ShutdownAll();
            AppServices.Clear();
            _instance = null;
        }

        private void ConfigureRuntimeSettings()
        {
            if (_targetFrameRate > 0)
            {
                Application.targetFrameRate = _targetFrameRate;
            }
        }

        private void InitializeCoreServices()
        {
            _registry = new ServiceRegistry();
            AppServices.SetRegistry(_registry);

            var eventBus = new EventBus();
            _registry.Register<IEventBus>(eventBus);

            var sceneNavigator = new SceneNavigator(eventBus);
            _registry.Register<ISceneNavigator>(sceneNavigator);

            RcXLogger.Info("Core platform services initialized.");
            eventBus.Publish(new BootstrapCompletedEvent());
        }
    }
}
