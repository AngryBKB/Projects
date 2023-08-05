#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;

namespace Framework.Core
{
    internal class AssetsDebuggerDefine
    {
        public static readonly Guid MsgSendEditorToPlayer = new Guid("e34a5702dd353724aa315fb8011f08c3");
        public static readonly Guid MsgSendPlayerToEditor = new Guid("4d1926c9df5b052469a1c63448b7609a");
    }
}

#endif