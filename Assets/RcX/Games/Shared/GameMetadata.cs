using UnityEngine;

namespace RcX.Games.Shared
{
    /// <summary>
    /// Data-driven descriptor for an independent RcX game module.
    /// Allows adding new games to the catalog without modifying core platform code.
    /// </summary>
    [CreateAssetMenu(fileName = "GameMetadata", menuName = "RcX/Games/Game Metadata")]
    public sealed class GameMetadata : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _gameId;
        [SerializeField] private string _displayNameKey;
        [SerializeField] private string _descriptionKey;
        [SerializeField] private GameCategory _category;

        [Header("Navigation")]
        [SerializeField] private string _entrySceneName;
        [SerializeField] private bool _isEnabled = true;

        [Header("Capabilities")]
        [SerializeField] private bool _supportsOffline = true;
        [SerializeField] private bool _supportsAiOpponent;
        [SerializeField] private bool _supportsOnlineMultiplayer;

        public string GameId => _gameId;
        public string DisplayNameKey => _displayNameKey;
        public string DescriptionKey => _descriptionKey;
        public GameCategory Category => _category;
        public string EntrySceneName => _entrySceneName;
        public bool IsEnabled => _isEnabled;
        public bool SupportsOffline => _supportsOffline;
        public bool SupportsAiOpponent => _supportsAiOpponent;
        public bool SupportsOnlineMultiplayer => _supportsOnlineMultiplayer;
    }
}
