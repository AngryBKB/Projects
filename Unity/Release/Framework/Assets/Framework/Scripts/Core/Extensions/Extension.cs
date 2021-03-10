using System;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core
{
    public static partial class Extension
    {
        internal static void SInvoke(this OnEvent onEvent, params object[] args)
        {
            try
            {
                onEvent?.Invoke(args);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        internal static void SInvoke(this Callback callback)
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

        internal static void SInvoke<T>(this Callback<T> callback, T t)
        {
            try
            {
                callback?.Invoke(t);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        public static string AltDirStyle(this string str)
        {
            return str.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        public static T RequireComponent<T>(this GameObject gameObject) where T : Component
        {
            var component = gameObject.GetComponent<T>();
            if (component == null)
            {
                component = gameObject.AddComponent<T>();
            }

            return component;
        }

        public static void AddListener(this Button button, UnityAction call, bool clearOther = false)
        {
            if (clearOther)
            {
                button.onClick.RemoveAllListeners();
            }

            button.onClick.AddListener(call);
        }

        public static bool IsError(this UnityWebRequest webRequest)
        {
#if UNITY_2020_1_OR_NEWER
            return webRequest == null || webRequest.result > UnityWebRequest.Result.Success;
#else
            return webRequest == null || webRequest.isNetworkError || webRequest.isHttpError;
#endif
        }
    }

#if UNITY_EDITOR
    public static partial class Extension
    {
        public static bool IsMetaFile(this string str)
        {
            return Path.GetExtension(str) == PathUtility.MetaExt;
        }

        public static bool IsNotMetaFile(this string str)
        {
            return Path.GetExtension(str) != PathUtility.MetaExt;
        }

        public static bool IsManifestFile(this string str)
        {
            return Path.GetExtension(str) == PathUtility.ManifestExt;
        }

        public static bool IsNotManifestFile(this string str)
        {
            return Path.GetExtension(str) != PathUtility.ManifestExt;
        }
    }
#endif
}