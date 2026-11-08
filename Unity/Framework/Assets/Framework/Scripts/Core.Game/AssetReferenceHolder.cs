using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core.Game
{
    public class AssetReferenceHolder : MonoSingleton<AssetReferenceHolder>
    {
        [SerializeField]
        private float interval = 60;

        [SerializeField]
        private int releaseCount = 20;

        private float timer;
        private readonly List<AssetReference> references = new List<AssetReference>();

        protected override void Init()
        {
            if (GameApplication.hasInstance)
            {
                GameApplication.quittingAction.Add(Clear);
            }
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= interval)
            {
                timer = 0;
                var count = 0;
                for (var i = references.Count - 1; i >= 0; i--)
                {
                    var reference = references[i];
                    if (reference.holder == null)
                    {
                        references.RemoveAt(i);
                        reference.asset.Release();

                        count += 1;
                        if (count > releaseCount)
                        {
                            break;
                        }
                    }
                }
            }
        }

        public void AddReference(Object holder, Asset asset)
        {
            references.Add(new AssetReference(holder, asset));
        }
        
        public void RemoveReference(Object holder)
        {
            for (var i = references.Count - 1; i >= 0; i--)
            {
                var reference = references[i];
                if (reference.holder == holder)
                {
                    references.RemoveAt(i);
                }
            }
        }

        public void RemoveReference(Object holder, Asset asset)
        {
            for (var i = references.Count - 1; i >= 0; i--)
            {
                var reference = references[i];
                if (reference.holder == holder && reference.asset == asset)
                {
                    references.RemoveAt(i);
                    break;
                }
            }
        }
        
        public void Clear()
        {
            for (var i = references.Count - 1; i >= 0; i--)
            {
                var reference = references[i];
                if (reference.holder == null)
                {
                    reference.asset.Release();
                }
            }
            
            references.Clear();
        }

        protected override void OnDestroy()
        {
            if (GameApplication.hasInstance)
            {
                GameApplication.quittingAction.Remove(Clear);
            }
            
            Clear();
            base.OnDestroy();
        }

        private readonly struct AssetReference
        {
            public readonly Object holder;
            public readonly Asset asset;
            
            public AssetReference(Object holder, Asset asset)
            {
                this.holder = holder;
                this.asset = asset;
            }
        }
    }
}