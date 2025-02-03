using System.Collections.Generic;
using System.Linq;
using Framework.Logger;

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
                        Log.WarningFormat("already exist same key({0}) in language!", key);
                    }
                }
                else
                {
                    Log.ErrorFormat("error line({0}) in language!", lang);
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
        
        public string Get(string key, object arg0)
        {
            if (languages.TryGetValue(key, out var res))
            {
                try
                {
                    return StringUtility.Format(res, arg0);
                }
                catch
                {
                    return $"format error({key})";
                }
            }

            return $"not exist({key})";
        }
        
        public string Get(string key, object arg1, object arg2)
        {
            if (languages.TryGetValue(key, out var res))
            {
                try
                {
                    return StringUtility.Format(res, arg1, arg2);
                }
                catch
                {
                    return $"format error({key})";
                }
            }

            return $"not exist({key})";
        }
        
        public string Get(string key, object arg1, object arg2, object arg3)
        {
            if (languages.TryGetValue(key, out var res))
            {
                try
                {
                    return StringUtility.Format(res, arg1, arg2, arg3);
                }
                catch
                {
                    return $"format error({key})";
                }
            }

            return $"not exist({key})";
        }

        public string Get(string key, params object[] args)
        {
            if (languages.TryGetValue(key, out var res))
            {
                try
                {
                    return StringUtility.Format(res, args);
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

        public void Clear()
        {
            languages.Clear();
        }

        public void Dispose()
        {
            Clear();
        }
    }
}