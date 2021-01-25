using System;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Framework.Core {
    public static class Extension {
        public static void SafeInvoke(this Callback callback)
        {
            try
            {
                callback?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
        
        public static void SafeInvoke(this Callback<Object> callback, Object obj) {
            try {
                callback?.Invoke(obj);
            }
            catch (Exception e) {
                Debug.LogException(e);
            }
        }
    
        public static void SafeInvoke(this Callback<Object[]> callback, Object[] objs) {
            try {
                callback?.Invoke(objs);
            }
            catch (Exception e) {
                Debug.LogException(e);
            }
        }

        internal static void SafeInvoke(this Callback<RefCounter> callback, RefCounter refCounter) {
            try {
                callback?.Invoke(refCounter);
            }
            catch (Exception e) {
                Debug.LogException(e);
            }
        }

        public static bool IsMetaFile(this string str) {
            return Path.GetExtension(str) == PathUtility.MetaExt;
        }
        
        public static bool IsNotMetaFile(this string str) {
            return Path.GetExtension(str) != PathUtility.MetaExt;
        }

        public static bool IsManifestFile(this string str) {
            return Path.GetExtension(str) == PathUtility.ManifestExt;
        }

        public static bool IsNotManifestFile(this string str) {
            return Path.GetExtension(str) != PathUtility.ManifestExt;
        }

        public static string AltDirStyle(this string str) {
            return str.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        public static void AddListener(this Button button, UnityAction call, bool clearOther = false)
        {
            if (clearOther)
            {
                button.onClick.RemoveAllListeners();
            }

            button.onClick.AddListener(call);
        }
    }
}