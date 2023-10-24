using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    public sealed class LocalizationManager : Manager
    {
        [SerializeField]
        private string languageKey = "LocalizationManager-languageKey";
        private readonly Localizations localizations = new Localizations();
        private Language language;

        public override IEnumerator Init()
        {
            //yield return base.Entry();
            language = (Language)GameEntry.settings.GetInt(languageKey);
            if (language == Language.Unspecified)
            {
                language = SystemHelper.systemLanguage;
            }

            var suffix = SystemHelper.GetLanguageSuffix(language);
            var asset = GameEntry.assets.LoadAsset($"Languages/Language_{suffix}.txt", typeof(TextAsset));
            yield return asset;
            
            localizations.Parse(asset.textAsset.text);
            asset.Release();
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

        public override void Dispose()
        {
            localizations.Dispose();
            base.Dispose();
        }
    }
}