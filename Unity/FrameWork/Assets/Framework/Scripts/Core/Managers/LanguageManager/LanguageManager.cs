using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    public sealed class LanguageManager : Manager<LanguageManager> {
        private readonly Dictionary<string, string> languages = new Dictionary<string, string>();

        private LanguageManager() {
        
        }

        public override void Start() {
            var asset = ResourceManager.Instance.LoadAsset<TextAsset>("Languages/Language");
            ParseLanguage(asset.text);
            ResourceManager.Instance.UnloadAsset(asset);
        }

        private void ParseLanguage(string langText) {
            string[] langs = langText.Split('\n');
            char[] separator = new[] {'='};
            foreach (var lang in langs) {
                if (string.IsNullOrEmpty(lang) || lang.TrimStart().StartsWith("//")) {
                    continue;
                }

                string[] kv = lang.Split(separator, 2);
                string key = kv[0].Trim();
                if (kv.Length == 2 && !string.IsNullOrEmpty(key)) {
                    string value = kv[1].Trim().Replace("\\n", "\n");
                    if (!languages.ContainsKey(key)) {
                        languages.Add(key, value);
                    }
                    else {
                        Log.Warning($"[Language Manager:ParseLanguage] already exist same key({key}) in language!");
                    }
                }
                else {
                    Log.Warning($"[Language Manager:ParseLanguage] error line({lang}) in language!");
                }
            }
        }

        public string Get(string key, params object[] args) {
            if (languages.TryGetValue(key, out var res)) {
                try {
                    return string.Format(res, args);
                }
                catch {
                    return $"[Language Manager:Get] language for <color=#FF0000>{key}</color> is not correct format!";
                }
            }

            return $"[Language Manager:Get] not exist language for <color=#FF0000>{key}</color>!";
        }

        public bool IsExist(string key) {
            return languages.ContainsKey(key);
        }

        public override void Dispose() {
            languages.Clear();
            
            base.Dispose();
        }
    }
}