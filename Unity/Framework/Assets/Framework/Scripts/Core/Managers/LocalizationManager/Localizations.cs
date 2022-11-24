using System.Collections.Generic;
using System.Linq;

namespace Framework.Core
{
    public class Localizations
    {
        private readonly Dictionary<string, string> languages = new Dictionary<string, string>(128);
        
        public void Parse(string text)
        {
            languages.Clear();
            var langs = text.Split('\n').Select(str => str.TrimStart());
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
                        Log.Warning($"already exist same key({key}) in language!");
                    }
                }
                else
                {
                    Log.Error($"error line({lang}) in language!");
                }
            }
        }

        public string Get(string key)
        {
            if (languages.TryGetValue(key, out var res))
            {
                return res;
            }

            return $"not exist({key})";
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

        public void Dispose()
        {
            languages.Clear();
        }
    }
}