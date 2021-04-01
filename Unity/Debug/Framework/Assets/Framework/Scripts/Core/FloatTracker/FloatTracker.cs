using UnityEngine;

namespace Framework.Core
{
    public class FloatTracker : ReusableObject
    {
        public Transform target;
        public new Camera camera;
        public ModeType modeType;
        public UpdateType updateType;
        
        private Vector3 targetOffset;
        private Vector3 screenOffset;

        private Vector3 rawOffset;
        private Vector3 finalOffset;

        protected override void OnSpawn(params object[] args)
        {
            camera = (Camera) args[0];
            target = (Transform) args[1];
            targetOffset = (Vector3) args[2];
            screenOffset = (Vector3) args[3];
            transform.localScale = Vector3.one;
            
            CaluateOffset();
        }

        public void SetTargetOffset(Vector3 offset)
        {
            targetOffset = offset;
            CaluateOffset();
        }

        public void SetScreenOffset(Vector3 offset)
        {
            screenOffset = offset;
            CaluateOffset();
        }

        public void ScreenResolutionChanged()
        {
            CaluateOffset();
        }

        public void CaluateOffset()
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

        protected virtual void Update()
        {
            if (updateType == UpdateType.Update)
            {
                DoUpdate();
            }
        }

        protected virtual void LateUpdate()
        {
            if (updateType == UpdateType.LateUpdate)
            {
                DoUpdate();
            }
        }

        protected virtual void FixedUpdate()
        {
            if (updateType == UpdateType.FixedUpdate)
            {
                DoUpdate();
            }
        }

        private void DoUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector2 screenPos;
            if (modeType == ModeType.TwoD)
            {
                screenPos = camera.WorldToScreenPoint(target.position + rawOffset) + finalOffset;
            }
            else
            {
                Log.Error("Not Implemented");
                screenPos = Vector2.zero;
            }
            
            transform.localPosition = screenPos;
        }
    }
}