using Framework.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Framework.Core.Game;
using State = Framework.Core.Game.XComponentLoadOperation.State;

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

        private XComponentLoadOperation modelOperation;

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

        private void OnEnable()
        {
            if (modelOperation != null && modelOperation.state == State.Waiting)
            {
                LoadModelInternal();
            }
        }
        
        public XComponentLoadOperation LoadModel(string path, int width = 512, int height = 512)
        {
            XComponentLoadOperation.CheckLastOperation(ref modelOperation);

            if (string.IsNullOrEmpty(path))
            {
                UnloadModel();
                return XComponentLoadOperation.errorOperation;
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

            modelOperation = new XComponentLoadOperation(this, path, null);
            if (enabled)
            {
                LoadModelInternal();
            }
            
            return modelOperation;
        }

        private void LoadModelInternal()
        {
            asset = Assets.current.LoadAssetAsync<GameObject>(modelOperation.path);
            
            modelOperation.SetState(State.Loading);
            asset.OnComplete += OnLoadModelComplete;
        }
        
        private void OnLoadModelComplete(Asset _)
        {
            var info = modelOperation;
            modelOperation = null;
            
            info.SetState(State.Loaded);
            if (asset.isError)
            {
                info.MarkError();
            }
            
            if (!info.isError)
            {
                var go = asset.Instantiate();
                modelRenderer.AddChild(go);
            }

            info.Complete();
        }

        private void UnloadModel()
        {
            UnloadModelAsset();
            XComponentLoadOperation.CheckLastOperation(ref modelOperation);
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
            if (modelRenderer != null && ModelRendererPool.hasInstance)
            {
                ModelRendererPool.Instance.Release(modelRenderer);
                modelRenderer = null;
            }
            
            UnloadModel();
            modelRenderer = null;
        }
    }
}