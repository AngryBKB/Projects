using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    public static class Extension {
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
    }
}