using Framework.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Framework.Core.Game;

namespace Examples
{
    [RequireComponent(typeof(RawImage))]
    public class ModelImage : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField]
        private Vector3 cameraPosition = new Vector3(0, 0, -5);

        [SerializeField]
        private Vector3 cameraRotation = Vector3.zero;

        [SerializeField]
        private float rotateSpeed;
        
        private RawImage cachedImage;
        private ModelRenderer modelRenderer;
        private Asset asset;
        private bool isDragging;

        private XComponentLoadInfo<ModelImage> modelInfo;

        public RawImage image
        {
            get
            {
                if (cachedImage == null)
                {
                    cachedImage = GetComponent<RawImage>();
                }
                
                return cachedImage;
            }
        }

        public Asset LoadModel(string path, Callback<ModelImage> onLoaded = null, int width = 512, int height = 512)
        {
            if (string.IsNullOrEmpty(path))
            {
                UnloadModel();
                return null;
            }
            
            if (modelRenderer == null)
            {
                modelRenderer = ModelRendererPool.Instance.Get();
                modelRenderer.SetCameraPositionAndRotation(cameraPosition, Quaternion.Euler(cameraRotation));
            }
            else
            {
                modelRenderer.ClearChilds();
            }
            
            modelRenderer.Render(width, height);
            image.texture = modelRenderer.GetRenderTexture();
            
            UnloadModelAsset();

            modelInfo = new XComponentLoadInfo<ModelImage>(path, null, onLoaded);
            asset = Assets.current.LoadAssetAsync<GameObject>(path);
            asset.OnComplete += OnLoadModelComplete;
            return asset;
        }

        private void OnLoadModelComplete(Asset _)
        {
            var go = asset.Instantiate();
            modelRenderer.AddChild(go);
            if (modelInfo.onLoaded != null)
            {
                modelInfo.onLoaded.Invoke(this);
            }
        }

        private void UnloadModel()
        {
            modelInfo = XComponentLoadInfo<ModelImage>.empty;
            UnloadModelAsset();
        }

        private void UnloadModelAsset()
        {
            if (asset != null)
            {
                asset.OnComplete -= OnLoadModelComplete;
                asset.Release();
                asset = null;
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (isDragging)
            {
                var move = -eventData.delta.x * rotateSpeed * Time.deltaTime;
                modelRenderer.Rotate(new Vector3(0, move, 0));
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
        }
        
        private void OnDestroy()
        {
            UnloadModel();
            if (ModelRendererPool.hasInstance)
            {
                ModelRendererPool.Instance.Release(modelRenderer);
            }
            
            modelRenderer = null;
        }
    }
}