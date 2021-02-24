using System;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Framework.Core {
    public static class Extension {
        internal static void SafeInvoke(this OnEvent onEvent, params object[] args) {
            try {
                onEvent?.Invoke(args);
            }
            catch (Exception e) {
                Log.Exception(e);
            }
        }

        internal static void SafeInvoke(this Callback<Asset> callback, Asset asset) {
            try {
                callback?.Invoke(asset);
            }
            catch (Exception e) {
                Log.Exception(e);
            }
        }

#if UNITY_EDITOR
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
#endif

        public static string AltDirStyle(this string str) {
            return str.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        public static T RequireComponent<T>(this GameObject gameObject) where T : Component {
            T component = gameObject.GetComponent<T>();
            if (component == null) {
                component = gameObject.AddComponent<T>();
            }
            
            return component;
        }

        public static void AddListener(this Button button, UnityAction call, bool clearOther = false) {
            if (clearOther) {
                button.onClick.RemoveAllListeners();
            }

            button.onClick.AddListener(call);
        }
    }
}