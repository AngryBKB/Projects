#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;

namespace Framework.Core
{
    [Serializable]
    public class AssetsDebuggerData
    {
        public int frame;
        public List<AssetsDebuggerAssetData> assetDatas = new List<AssetsDebuggerAssetData>();
        public List<AssetsDebuggerFileData> fileDatas = new List<AssetsDebuggerFileData>();
    }

    [Serializable]
    public class AssetsDebuggerAssetData
    {
        public string assetPath;
        public string status;
        public int RefCount;
        public List<AssetsDebuggerFileData> fileDatas = new List<AssetsDebuggerFileData>();
    }

    [Serializable]
    public struct AssetsDebuggerFileData
    {
        public string bunldeName;
        public string loadPath;
        public string status;
        public int method;
        public byte key;
        public int refCount;
    }
}

#endif