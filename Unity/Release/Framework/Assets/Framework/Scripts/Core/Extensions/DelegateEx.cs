using System;

namespace Framework.Core
{
    public static class DelegateEx
    {
        public static void SInvoke(this OnEvent self, params object[] args)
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

        public static void SInvoke(this Callback self)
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

        public static void SInvoke<T>(this Callback<T> self, T t)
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