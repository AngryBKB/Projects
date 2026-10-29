using System.Collections;
using UnityEngine;

namespace Framework.Core.Game
{
    public sealed class LocalizationManager : Manager
    {
        [SerializeField]
        private string languageKey = "LocalizationManager-languageKey";

        [SerializeField]
        private string languagePath = "Languages/Language_{0}.txt";

        private readonly Localizations localizations = new Localizations();
        private Language language;

        protected internal override IEnumerator OnStart()
        {
            //yield return base.Entry();
            language = (Language) GameEntry.settings.GetInt(languageKey);
            if (language == Language.Unspecified)
            {
                language = SystemHelper.systemLanguage;
            }

            yield return LoadLanguage(language);
        }

        public string GetLanguagePath(Language l)
        {
            var suffix = SystemHelper.GetLanguageSuffix(l);
            return string.Format(languagePath, suffix);
        }

        public Language GetLanguage()
        {
            return language;
        }

        public void SetLanguage(Language newLanguage)
        {
            if (language == newLanguage)
            {
                return;
            }

            language = newLanguage;
            if (language == Language.Unspecified)
            {
                language = SystemHelper.systemLanguage;
                GameEntry.settings.DeleteKey(languageKey);
            }
            else
            {
                GameEntry.settings.SetInt(languageKey, (int)language);
            }

            StartCoroutine(LoadLanguage(language));
        }

        private IEnumerator LoadLanguage(Language loadLanguage)
        {
            var path = GetLanguagePath(loadLanguage);
            var asset = Assets.current.LoadAssetAsync<TextAsset>(path);
            using var assetScope = new AssetScope(asset);
            yield return asset;

            if (loadLanguage != language || asset.isError || asset.textAsset == null)
            {
                yield break;
            }
            
            localizations.Parse(asset.textAsset.text);
            GameApplication.events.Dispatch(LanguageEventType.LanguageChanged);
        }
        
        // public bool IsLanguageDirty
        // {
        //     get
        //     {
        //         if (GameEntry.settings.HasKey(languageKey))
        //         {
        //             return (Language)GameEntry.settings.GetInt(languageKey) != language;
        //         }
        //         
        //         return false;
        //     }
        // }

        public string Get(string key)
        {
            return localizations.Get(key);
        }
        
        public string Get(string key, object arg0)
        {
            return localizations.Get(key, arg0);
        }
        
        public string Get(string key, object arg0, object arg1)
        {
            return localizations.Get(key, arg0, arg1);
        }
        
        public string Get(string key, object arg0, object arg1, object arg2)
        {
            return localizations.Get(key, arg0, arg1, arg2);
        }

        public string Get(string key, params object[] args)
        {
            return localizations.Get(key, args);
        }

        public bool IsExist(string key)
        {
            return localizations.IsExist(key);
        }

        public void Clear()
        {
            localizations.Clear();
        }

        protected internal override void OnDispose()
        {
            localizations.Dispose();
        }
    }
}