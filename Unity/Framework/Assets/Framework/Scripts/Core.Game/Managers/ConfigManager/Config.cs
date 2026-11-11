#pragma warning disable CS0649
using System;
using System.Collections.Generic;
using Framework.Buffers;

namespace Framework.Core.Game
{
    /// <summary>
    /// 配置基类。构造函数由 CoreGameILPP 在编译后生成，源码里不要再声明。
    /// Config(int id) 会把 id 写入 ID。
    /// 子类的 (int id, BinaryBuffer buffer) 会调用 base(id)，再按字段声明顺序读取 buffer。基类字段在前，同一层按声明顺序。
    /// int 枚举先读成 int 再写入字段。编译器仍会保留无参构造函数，创建配置时使用登记的工厂，而不是反射。
    /// readonly 字段在源码里没有赋值，所以文件开头关闭了 CS0649。
    /// </summary>
    public abstract class Config
    {
        public readonly int ID;

        private static readonly Dictionary<Type, Func<int, BinaryBuffer, Config>> factories = new Dictionary<Type, Func<int, BinaryBuffer, Config>>();

        public static void Register(Type type, Func<int, BinaryBuffer, Config> factory)
        {
            factories[type] = factory;
        }

        internal static Config Create(Type type, int id, BinaryBuffer buffer)
        {
            if (type != null && factories.TryGetValue(type, out var factory))
            {
                return factory(id, buffer);
            }

            return null;
        }
    }
}