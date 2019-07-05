using System;
using System.Collections.Generic;
using UnityEngine;

public class LanguageManager : Manager<LanguageManager> {
    private readonly Dictionary<string, string> languages = new Dictionary<string, string>();

    private LanguageManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        ResourcesManager.Load<TextAsset>(args[0] as string, asset => {
            ParseLanguage(asset.text);
            callback?.Invoke();
        });
    }

    private void ParseLanguage(string lang) {
        string[] langs = lang.Split('\n');
        foreach (var lan in langs) {
            if (string.IsNullOrEmpty(lan) || lan.TrimStart().StartsWith("//")) {
                continue;
            }

            string[] kv = lan.Split('=');
            if (kv.Length >= 2) {
                string key = kv[0].Trim();
                string value = kv[1].Trim().Replace("\\n", "\n");
                if (!languages.ContainsKey(key)) {
                    languages.Add(key, value);
                }
                else {
                    Debug.LogWarning("already exist same key in language! key: " + key);
                }
            }
            else {
                Debug.LogWarning("error line in language! lien: " + lan);
            }
        }
    }

    public string Get(string key, params object[] args) {
        if (languages.TryGetValue(key, out var res)) {
            try {
                return string.Format(res, args);
            }
            catch {
                return "language for <color=#FF0000>" + key + "</color> is not correct format!";
            }
        }

        return "not exist language for <color=#FF0000>" + key + "</color>!";
    }
}

public static class Language {
    public static string Get(string key, params object[] args) {
        return LanguageManager.Instance.Get(key, args);
    }
}