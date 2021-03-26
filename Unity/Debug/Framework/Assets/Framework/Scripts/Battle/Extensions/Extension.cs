using System;
using System.IO;
using UnityEngine;

namespace Framework.Battle
{
    public static class Extension
    {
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
    }
}