using System;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core
{
    public static partial class Extension
    {
        internal static void SInvoke(this OnEvent self, params object[] args)
        {
            try
            {
                self?.Invoke(args);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        internal static void SInvoke(this Callback self)
        {
            try
            {
                self?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        internal static void SInvoke<T>(this Callback<T> self, T t)
        {
            try
            {
                self?.Invoke(t);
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

        #region Unity API
        
        public static void Identity<T>(this T self) where T : Component
        {
            var transform = self.transform;
            transform.position = Vector3.zero;
            transform.rotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }

        public static void LocalIdentity<T>(this T self) where T : Component
        {
            var transform = self.transform;
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }
        
        public static void SetPosition(this GameObject self, float x, float y, float z)
        {
            self.transform.position = new Vector3(x, y, z);
        }
        
        public static void SetPosition<T>(this T self, float x, float y, float z) where T : Component
        {
            self.transform.position = new Vector3(x, y, z);
        }

        public static void SetLocalPosition(this GameObject self, float x, float y, float z)
        {
            self.transform.localPosition = new Vector3(x, y, z);
        }
        
        public static void SetLocalPosition<T>(this T self, float x, float y, float z) where T : Component
        {
            self.transform.localPosition = new Vector3(x, y, z);
        }
        
        public static void Show(this GameObject self)
        {
            self.SetActive(true);
        }

        public static void Show<T>(this T self) where T : Component
        {
            self.gameObject.SetActive(true);
        }

        public static void Hide(this GameObject self)
        {
            self.SetActive(false);
        }

        public static void Hide<T>(this T self) where T : Component
        {
            self.gameObject.SetActive(false);
        }

        public static void SetParent(this GameObject self, Transform parent, bool worldPositionStays = true)
        {
            self.transform.SetParent(parent, worldPositionStays);
        }
        
        public static void SetParent<T>(this T self, Transform parent, bool worldPositionStays = true) where T : Component
        {
            self.transform.SetParent(parent, worldPositionStays);
        }

        public static T RequireComponent<T>(this GameObject self) where T : Component
        {
            var component = self.GetComponent<T>();
            if (component == null)
            {
                component = self.AddComponent<T>();
            }

            return component;
        }

        public static void AddListener(this Button self, UnityAction action, bool clearOther = false)
        {
            if (clearOther)
            {
                self.onClick.RemoveAllListeners();
            }

            self.onClick.AddListener(action);
        }

        public static void AddListenerAsync(this Button self, Func<UniTaskVoid> action, bool clearOther = false)
        {
            if (clearOther)
            {
                self.onClick.RemoveAllListeners();
            }
            
            self.onClick.AddListener(() => action().Forget());
        }

        public static bool IsError(this UnityWebRequest self)
        {
#if UNITY_2020_1_OR_NEWER
            return self == null || self.result > UnityWebRequest.Result.Success;
#else
            return self == null || self.isNetworkError || self.isHttpError;
#endif
        }

        #endregion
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