using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    public sealed class LocalizationManager : Manager
    {
        [SerializeField]
        private string languageKey = "LocalizationManager-languageKey";
        private readonly LocalizationHelper helper = new LocalizationHelper();
        private Language language;

        public override IEnumerator Entry()
        {
            //yield return base.Entry();
            language = (Language)GameEntry.settings.GetInt(languageKey);
            if (language == Language.Unspecified)
            {
                language = SystemHelper.systemLanguage;
            }

            var suffix = SystemHelper.GetLanguageSuffix(language);
            var asset = GameEntry.resource.LoadAsset($"Languages/Language_{suffix}.txt");
            yield return asset;
            helper.ParseLanguage(asset.textAsset.text);
            asset.Release();
        }

        public Language GetLanguage()
        {
            return language;
        }

        public void SetLanguage(Language l)
        {
            language = l;
            if (language == Language.Unspecified)
            {
                language = SystemHelper.systemLanguage;
                GameEntry.settings.DeleteKey(languageKey);
            }
            else
            {
                GameEntry.settings.SetInt(languageKey, language.GetHashCode());
            }
        }

        public bool IsLanguageDirty
        {
            get
            {
                if (GameEntry.settings.HasKey(languageKey))
                {
                    return (Language)GameEntry.settings.GetInt(languageKey) != language;
                }
                
                return false;
            }
        }

        public string Get(string key, params object[] args)
        {
            return helper.Get(key, args);
        }

        public bool IsExist(string key)
        {
            return helper.IsExist(key);
        }

        public override void Dispose()
        {
            helper.Dispose();
            base.Dispose();
        }
    }
}