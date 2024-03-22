using System;
using Framework.Logger;

namespace Framework.Core
{
    public static class DelegateEx
    {
        public static void TryInvoke(this EventDelegate self, params object[] args)
        {
            try
            {
                self?.Invoke(args);
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        public static void TryInvoke(this Callback self)
        {
            try
            {
                self?.Invoke();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        public static void TryInvoke<T>(this Callback<T> self, T t)
        {
            try
            {
                self?.Invoke(t);
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }
    }
}