using Framework.Core.Game;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public class UIFloat : MonoBehaviour
    {
        public Transform target;
        public Camera viewCam;
        public ModeType modeType = ModeType.TwoD;

        public Vector3 targetOffset = Vector3.zero;
        public Vector3 screenOffset = Vector3.zero;

        private Vector3 rawOffset = Vector3.zero;
        private Vector3 finalOffset = Vector3.zero;

        public void Setup()
        {
            CalculateOffset();
        }

        public void SetTarget(Transform t)
        {
            target = t;
        }

        public void SetTargetOffset(Vector3 offset)
        {
            targetOffset = offset;
            CalculateOffset();
        }

        public void SetScreenOffset(Vector3 offset)
        {
            screenOffset = offset;
            CalculateOffset();
        }

        public void ScreenResolutionChanged()
        {
            CalculateOffset();
        }

        private void CalculateOffset()
        {
            rawOffset = targetOffset;
            if (target != null)
            {
                var meshFilter = target.GetComponent<MeshFilter>();
                if (meshFilter != null && meshFilter.sharedMesh != null)
                {
                    rawOffset += new Vector3(0, meshFilter.sharedMesh.bounds.size.y * target.localScale.y / 2f, 0);
                }
            }

            finalOffset = screenOffset - new Vector3(Screen.width / 2f, Screen.height / 2f, 0);
        }

        public void OnUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 screenPos;
            if (modeType == ModeType.TwoD)
            {
                var point = viewCam.WorldToScreenPoint(target.position + rawOffset);
                screenPos = point + finalOffset;
                screenPos.z = 0;
            }
            else
            {
                Log.Error("Not Implemented");
                screenPos = Vector3.zero;
            }

            transform.localPosition = screenPos;
        }
    }
}