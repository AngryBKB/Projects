namespace Framework.Core.Game
{
    public readonly struct XComponentLoadInfo<T>
    {
        public readonly string path;
        public readonly string name;
        public readonly Callback<T> onLoaded;

        public static readonly XComponentLoadInfo<T> empty = new XComponentLoadInfo<T>();

        public XComponentLoadInfo(string path, string name, Callback<T> onLoaded)
        {
            this.path = path;
            this.name = name;
            this.onLoaded = onLoaded;
        }
    }
}