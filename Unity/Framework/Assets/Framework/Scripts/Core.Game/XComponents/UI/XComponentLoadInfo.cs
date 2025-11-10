using System;

namespace Framework.Core.Game
{
    public readonly struct XComponentLoadInfo<T> : IEquatable<XComponentLoadInfo<T>>
    {
        public readonly string path;
        public readonly string name;
        public readonly Callback<T> onLoaded;
        public readonly State state;

        public bool isEmpty
        {
            get
            {
                return this != empty;
            }
        }

        public static readonly XComponentLoadInfo<T> empty = new XComponentLoadInfo<T>();

        public enum State
        {
            None,
            Waiting,
            Loading,
            Loaded,
        }

        public XComponentLoadInfo(string path, string name, Callback<T> onLoaded)
        {
            this.path = path;
            this.name = name;
            this.onLoaded = onLoaded;
            state = State.None;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(path, name, onLoaded, state);
        }
        
        public override bool Equals(object obj)
        {
            return obj is XComponentLoadInfo<T> other && Equals(other);
        }

        public bool Equals(XComponentLoadInfo<T> other)
        {
            return other.path == path && other.name == name && other.onLoaded == onLoaded && state == other.state;
        }
        
        public static bool operator==(XComponentLoadInfo<T> left, XComponentLoadInfo<T> right)
        {
            return left.Equals(right);
        }
        
        public static bool operator!=(XComponentLoadInfo<T> left, XComponentLoadInfo<T> right)
        {
            return !(left == right);
        }
    }
}