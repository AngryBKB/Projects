using UnityEngine;
using UnityEngine.Rendering;

namespace Examples
{
    public abstract class CameraEffect : MonoBehaviour
    {
        [SerializeField]
        private CameraType cameraType = CameraType.UI;

        private void OnEnable()
        {
            CameraManager.AddEffect(cameraType, this);
        }

        public virtual void OnRender(CommandBuffer cmd, RTHandle src, RTHandle dest)
        {
            
        }

        private void OnDisable()
        {
            CameraManager.RemoveEffect(cameraType, this);
        }
    }
}