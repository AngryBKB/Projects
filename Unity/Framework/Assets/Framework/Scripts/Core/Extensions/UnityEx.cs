using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core
{
    public static class UnityEx
    {
        #region Unity API

        public static void Identity<T>(this T self) where T : Component
        {
            var transform = self.transform;
            //transform.position = Vector3.zero;
            //transform.rotation = Quaternion.identity;
            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            transform.localScale = Vector3.one;
        }

        public static void LocalIdentity<T>(this T self) where T : Component
        {
            var transform = self.transform;
            // transform.localPosition = Vector3.zero;
            // transform.localRotation = Quaternion.identity;
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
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
        
        public static void SetLocalPosition(this GameObject self, Vector3 position)
        {
            self.transform.localPosition = position;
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

        public static T Find<T>(this Transform self, string path)
        {
            var t = self.Find(path);
            if (t != null)
            {
                return t.GetComponent<T>();
            }

            return default;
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

        public static bool IsError(this UnityWebRequest self)
        {
#if UNITY_2020_1_OR_NEWER
            return self.result > UnityWebRequest.Result.Success;
#else
            return self.isNetworkError || self.isHttpError;
#endif
        }

        #endregion
    }
}