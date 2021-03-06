using UnityEngine;

#if UNITY_EDITOR
namespace Examples
{
    public class Test : MonoBehaviour
    {
        public bool culling;
        public CanvasRenderer canvasRenderer;

        private void Start()
        {
            canvasRenderer = GetComponent<CanvasRenderer>();
        }

        private void Update()
        {
            culling = canvasRenderer != null && canvasRenderer.cull;
        }
    }
}
#endif