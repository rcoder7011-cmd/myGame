namespace RcX.Core.Events
{
    /// <summary>
    /// Published once core platform services finish initializing during application startup.
    /// </summary>
    public readonly struct BootstrapCompletedEvent
    {
    }

    /// <summary>
    /// Published immediately before an asynchronous scene load begins.
    /// </summary>
    public readonly struct SceneTransitionStartedEvent
    {
        public string TargetScene { get; }

        public SceneTransitionStartedEvent(string targetScene)
        {
            TargetScene = targetScene;
        }
    }

    /// <summary>
    /// Published after a scene transition finishes activating.
    /// </summary>
    public readonly struct SceneTransitionCompletedEvent
    {
        public string ActiveScene { get; }

        public SceneTransitionCompletedEvent(string activeScene)
        {
            ActiveScene = activeScene;
        }
    }
}
