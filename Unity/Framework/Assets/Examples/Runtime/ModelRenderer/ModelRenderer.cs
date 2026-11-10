using Framework.Core;
using Framework.Core.Game;
using UnityEngine;

namespace Examples
{
    public class ModelRenderer : MonoBehaviour
    {
        [SerializeField]
        private Camera targetCamera;
        
        [SerializeField]
        private Transform modelPos;

        [SerializeField]
        private string layerName;

        private int layer;
        
        private RenderTexture texture;

        private void Awake()
        {
            layer = LayerMask.NameToLayer(layerName);
            targetCamera.cullingMask = LayerUtility.LayerToMask(layer);
        }

        public void Render()
        {
            var size = ScreenHelper.GetScreenSize();
            Render((int)size.x, (int)size.y);
        }

        public void Render(int width, int height)
        {
            gameObject.SetActive(true);

            if (texture != null && texture.width == width && texture.height == height)
            {
                return;
            }
            
            ReleaseTexture();

            texture = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
            targetCamera.targetTexture = texture;
        }

        public void AddChild(GameObject child)
        {
            var tran = child.transform;
            tran.SetParent(modelPos);

            LayerUtility.SetLayer(child, layer, true);
        }

        public void AddChild(GameObject child, Vector3 position, Quaternion rotation)
        {
            AddChild(child);
            child.transform.SetLocalPositionAndRotation(position, rotation);
        }

        public void ClearChilds()
        {
            var count = modelPos.childCount;
            for (var i = 0; i < count; i++)
            {
                Destroy(modelPos.GetChild(i).gameObject);
            }
        }

        public RenderTexture GetRenderTexture()
        {
            return texture;
        }

        public void SetCameraPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            targetCamera.transform.SetPositionAndRotation(position, rotation);
        }

        public void Rotate(Vector3 rotate)
        {
           modelPos.Rotate(rotate); 
        }

        private void ReleaseTexture()
        {
            if (texture != null)
            {
                targetCamera.targetTexture = null;
                RenderTexture.ReleaseTemporary(texture);
                texture = null;
            }
        }

        public void Dispose()
        {
            ReleaseTexture();
            ClearChilds();
            gameObject.SetActive(false);
        }
    }
}