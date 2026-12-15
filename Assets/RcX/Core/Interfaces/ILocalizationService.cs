using System;

namespace RcX.Core.Interfaces
{
    /// <summary>
    /// Platform localization contract prepared for English, Hindi, and future regional languages.
    /// </summary>
    public interface ILocalizationService : IService
    {
        string CurrentLanguageCode { get; }
        event Action<string> LanguageChanged;

        bool SetLanguage(string languageCode);
        string GetLocalizedText(string key);
    }
}
