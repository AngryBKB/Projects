using Framework.Pool;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class XCircleImage : MaskableGraphic
    {
        [SerializeField]
        private Texture m_Texture;

        [SerializeField, Min(0)]
        private float size = 50;

        [SerializeField]
        private float rotation;
        
        [SerializeField, Range(0, 1)]
        private float[] distances = new float[3] { 1 ,1, 1};
        
        /// <summary>
        /// Returns the texture used to draw this Graphic.
        /// </summary>
        public override Texture mainTexture
        {
            get
            {
                if (m_Texture == null)
                {
                    if (material != null && material.mainTexture != null)
                    {
                        return material.mainTexture;
                    }
                    
                    return s_WhiteTexture;
                }

                return m_Texture;
            }
        }
        
        public Texture texture {
            get {
                return m_Texture;
            }
            set {
                if (m_Texture == value)
                {
                    return;
                }
                
                m_Texture = value;
                SetVerticesDirty();
                SetMaterialDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            var pointCount = distances.Length;
            if (pointCount < 3)
            {
                return;
            }

            var rect = rectTransform;
            var rectSize = rect.rect.size;
            var offset = (Vector3)(rect.pivot * rectSize);
            var zeroPos = (Vector3)rectSize / 2 - offset;
            vh.AddVert(zeroPos, color, new Vector4(0.5f, 0.5f, 0, 0));

            var positions = ListPool<Vector3>.Get();
            var perRad = Mathf.PI * 2 / pointCount;
            var rotationRad = Mathf.Deg2Rad * rotation;
            
            for (var i = 0; i < pointCount; i++)
            {
                var rad = i * perRad + rotationRad;
                var point = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * (distances[i] * size) + zeroPos;

                var uv = (point + offset) / rectSize;
                vh.AddVert(point, color, uv);
            }

            for (var i = 0; i < pointCount - 1; i++)
            {
                vh.AddTriangle(i + 2, i + 1, 0);
            }
            
            vh.AddTriangle(1, pointCount, 0);
            
            ListPool<Vector3>.Release(positions);
        }
    }
}