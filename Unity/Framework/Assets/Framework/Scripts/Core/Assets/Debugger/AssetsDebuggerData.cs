#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;

namespace Framework.Core
{
    [Serializable]
    public class AssetsDebuggerData
    {
        public int frame;
        public List<AssetsDebuggerAssetData> assetDatas;
        public List<AssetsDebuggerFileData> fileDatas;
    }

    [Serializable]
    public class AssetsDebuggerAssetData
    {
        public string assetPath;
        public string status;
        public int refCount;
        public List<AssetsDebuggerFileData> fileDatas;
    }

    [Serializable]
    public struct AssetsDebuggerFileData
    {
        public string bundleName;
        public string loadPath;
        public string status;
        public int method;
        public byte key;
        public int refCount;
    }
}

#endif