namespace Framework.Core {
    public static class Language {
        public static string Get(string key, params object[] args) {
            return LanguageManager.Instance.Get(key, args);
        }
    }
}