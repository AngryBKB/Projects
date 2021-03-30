using UnityEngine;

namespace Framework
{
    public class FloatingTracker : MonoBehaviour
    {
        public Transform target;
        public new Camera camera;
        public Vector3 targetOffset;
        public Vector3 screenOffset;
        public ModeType modeType;
        public UpdateType updateType;

        private Vector3 topOffset;

        public void Init(Camera camera, Transform target, ModeType modeType = ModeType.TwoD)
        {
            Init(camera, target, Vector3.zero, Vector3.zero, modeType);
        }

        public void Init(Camera camera, Transform target, Vector3 targetOffset, Vector3 screenOffset, ModeType modeType = ModeType.TwoD)
        {
            this.camera = camera;
            this.target = target;
            this.targetOffset = targetOffset;
            this.screenOffset = screenOffset;
            this.modeType = modeType;
            CaluateTopOffset();
        }

#if UNITY_EDITOR
        protected virtual void Start()
        {
            CaluateTopOffset();
        }
#endif

        public void CaluateTopOffset()
        {
            topOffset = targetOffset;
            var meshFilter = target.GetComponent<MeshFilter>();
            if (meshFilter != null && meshFilter.sharedMesh != null)
            {
                var mesh = meshFilter.sharedMesh;
                topOffset += new Vector3(0, mesh.bounds.size.y * 0.5f * target.localScale.y, 0);
            }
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
                screenPos = camera.WorldToScreenPoint(target.position + topOffset) + screenOffset;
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