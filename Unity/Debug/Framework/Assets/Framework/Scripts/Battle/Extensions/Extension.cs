using System;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Battle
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
    }
}