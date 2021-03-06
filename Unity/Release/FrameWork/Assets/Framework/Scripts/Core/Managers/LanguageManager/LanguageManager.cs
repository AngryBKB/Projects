using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public sealed class LanguageManager : Manager<LanguageManager>
    {
        private readonly Dictionary<string, string> languages = new Dictionary<string, string>();

        private LanguageManager()
        {
        }

        public override void Start()
        {
            var asset = Assets.LoadAsset("Languages/Language", false);
            ParseLanguage(asset.textAsset.text);
            asset.Release();
        }

        private void ParseLanguage(string langText)
        {
            var langs = langText.Split('\n');
            var separator = new[] {'='};
            foreach (var lang in langs)
            {
                if (string.IsNullOrEmpty(lang) || lang.TrimStart().StartsWith("//"))
                {
                    continue;
                }

                var kv = lang.Split(separator, 2);
                var key = kv[0].Trim();
                if (kv.Length == 2 && !string.IsNullOrEmpty(key))
                {
                    var value = kv[1].Trim().Replace("\\n", "\n");
                    if (!languages.ContainsKey(key))
                    {
                        languages.Add(key, value);
                    }
                    else
                    {
                        Debug.LogWarning($"[Language Manager:ParseLanguage] already exist same key({key}) in language!");
                    }
                }
                else
                {
                    Debug.LogWarning($"[Language Manager:ParseLanguage] error line({lang}) in language!");
                }
            }
        }

        public string Get(string key, params object[] args)
        {
            if (languages.TryGetValue(key, out var res))
            {
                try
                {
                    return string.Format(res, args);
                }
                catch
                {
                    return $"format error({key})";
                }
            }

            return $"not exist({key})";
        }

        public bool IsExist(string key)
        {
            return languages.ContainsKey(key);
        }

        public override void Dispose()
        {
            languages.Clear();
            base.Dispose();
        }
    }
}