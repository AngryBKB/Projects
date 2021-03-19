using System.Collections.Generic;
using System.Linq;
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
            var langs = langText.Split('\n').Select(str => str.TrimStart());
            var separator = new[] {'='};
            foreach (var lang in langs)
            {
                if (string.IsNullOrEmpty(lang) || lang.StartsWith("//"))
                {
                    continue;
                }

                var kv = lang.Split(separator, 2);
                var key = kv[0];
                if (kv.Length == 2 && !string.IsNullOrEmpty(key))
                {
                    if (!languages.ContainsKey(key))
                    {
                        var value = kv[1].TrimEnd('\r').Replace("\\n", "\n");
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