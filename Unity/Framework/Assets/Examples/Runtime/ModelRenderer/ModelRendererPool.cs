using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class ModelRendererPool : MonoSingleton<ModelRendererPool>
    {
        private readonly List<ModelRenderer> caches = new List<ModelRenderer>(16);
        private Asset asset;

        private Transform cachedTransform;

        protected override void Init()
        {
            asset = GameEntry.assets.LoadAssetAsync<GameObject>("Prefabs/Model/ModelRenderer.prefab");
            cachedTransform = transform;
        }

        public ModelRenderer Get()
        {
            ModelRenderer modelRenderer;
            var count = caches.Count;
            if (count > 0)
            {
                var index = count - 1;
                modelRenderer = caches[index];
                caches.RemoveAt(index);
            }
            else
            {
                var go = asset.Instantiate();
                var tran = go.transform;
                tran.SetParent(cachedTransform);
                tran.Identity();
                
                modelRenderer = go.GetComponent<ModelRenderer>();
            }
            
            return modelRenderer;
        }

        public void Release(ModelRenderer modelRenderer)
        {
            if (modelRenderer != null)
            {
                modelRenderer.Dispose();
                caches.Add(modelRenderer);
            }
        }
    }
}