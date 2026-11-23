using System.Collections;
using Framework.Compress;
using Framework.Core;
using Framework.Core.Game;
using Framework.GameplayTags;
using Framework.Pool;
using UnityEngine;
using CachePool = Framework.Pool.CachePool;

namespace Examples
{
    public class ExampleEntry : GameEntry
    {
        protected override IEnumerator Start()
        {
            yield return base.Start();
            Application.lowMemory += OnLowMemory;
            yield return GameContext.procedure.Change<InitProcedure>();
        }

        protected override void Release()
        {
            Application.lowMemory -= OnLowMemory;
            ClearAllPool();
            base.Release();
        }

        public static void ClearAllPool()
        {
            GameplayTagQueryPool.Clear();
            GameplayTagQueryExpressionPool.Clear();
            GameplayTagContainerPool.Clear();
            
            ListPool.Clear();
            HashSetPool.Clear();
            DictionaryPool.Clear();
            ReferencePool.Clear();
            CachePool.Clear();
            StringEvaluator.Clear();
            GZipCompressor.Clear();
        }
        
        private static void OnLowMemory()
        {
            GlobalEvent.Publish(new LowMemoryEvent());
            ClearAllPool();
            var assets = Assets.current;
            if (assets == null || assets.UnloadUnusedAssets() == null)
            {
                Resources.UnloadUnusedAssets();
            }
        }
    }
}