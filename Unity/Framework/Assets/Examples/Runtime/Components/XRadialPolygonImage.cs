using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class XRadialPolygonImage : MaskableGraphic
    {
        [SerializeField]
        private Texture m_Texture;
        
        [SerializeField, Range(0, 360)]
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

            if (distances == null)
            {
                return;
            }

            var pointCount = distances.Length;
            if (pointCount < 3)
            {
                return;
            }

            var rect = GetPixelAdjustedRect();
            var half = Mathf.Min(rect.width, rect.height) * 0.5f;
            var center = rect.center;
            vh.AddVert(center, color, new Vector4(0.5f, 0.5f, 0, 0));

            var perRad = Mathf.PI * 2 / pointCount;
            var rotationRad = Mathf.Deg2Rad * rotation;
            
            for (var i = 0; i < pointCount; i++)
            {
                var rad = i * perRad + rotationRad;
                var circle = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                var point = circle * (distances[i] * half) + center;

                var uv = new Vector4(circle.x * 0.5f + 0.5f, circle.y * 0.5f + 0.5f, 0, 0);
                vh.AddVert(point, color, uv);
            }

            for (var i = 0; i < pointCount - 1; i++)
            {
                vh.AddTriangle(i + 2, i + 1, 0);
            }
            
            vh.AddTriangle(1, pointCount, 0);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            SetVerticesDirty();
        }
#endif
    }
}
