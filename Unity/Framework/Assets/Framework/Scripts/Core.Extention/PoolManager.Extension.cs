using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine;

namespace Framework.Core.Extention
{
    public static partial class Extensions
    {
        public static async UniTask<ReusableObjectOperation> GetObjectAsync(this PoolManager pool, string objectName, Transform parent = null, params object[] args)
        {
            var keeper = pool.GetObject(objectName, parent, args);
            await keeper;
            return keeper;
        }
    }
}