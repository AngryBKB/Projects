using System;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;

namespace Framework.Extention
{
    public static class UnityExtension
    {
        public static void AddListenerAsync(this Button self, Func<UniTaskVoid> action, bool clearOther = false)
        {
            if (clearOther)
            {
                self.onClick.RemoveAllListeners();
            }

            self.onClick.AddListener(() => action().Forget());
        }
    }
}