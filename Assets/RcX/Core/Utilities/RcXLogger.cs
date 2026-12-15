using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace RcX.Core.Utilities
{
    /// <summary>
    /// Centralized logging helper for RcX platform and module diagnostics.
    /// Info logs are compiled out in release builds unless explicitly enabled.
    /// </summary>
    public static class RcXLogger
    {
        private const string Prefix = "[RcX]";

        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        public static void Info(string message, Object context = null)
        {
            Debug.Log($"{Prefix} {message}", context);
        }

        public static void Warning(string message, Object context = null)
        {
            Debug.LogWarning($"{Prefix} {message}", context);
        }

        public static void Error(string message, Object context = null)
        {
            Debug.LogError($"{Prefix} {message}", context);
        }
    }
}
