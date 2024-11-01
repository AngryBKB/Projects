using Framework.Pool;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class XCircleImage : MaskableGraphic
    {
        [SerializeField]
        private Texture m_Texture = null;

        [SerializeField, Min(0)]
        private float size = 50;

        [SerializeField]
        private float rotation = 0;

        [SerializeField, Min(0)]
        private int pointCount = 3;
        
        [SerializeField, Range(0, 1)]
        private float[] pointDistances = new float[3] { 1 ,1, 1};

        [SerializeField, Range(0, 1)]
        private float borderWidth = 0.2f;

        [SerializeField, Range(0, 1)]
        private float borderUV = 1;

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            if (pointDistances.Length != pointCount)
            {
                var oldPointDistances = pointDistances;
                pointDistances = new float[pointCount];

                for (var i = 0; i < pointCount; i++)
                {
                    if (i < oldPointDistances.Length)
                    {
                        pointDistances[i] = oldPointDistances[i];
                    }
                    else
                    {
                        pointDistances[i] = 1;
                    }
                }
            }
        }
#endif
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
            if (pointCount < 3)
            {
                return;
            }

            var rect = rectTransform;
            var offset = (rect.pivot - new Vector2(0.5f, 0.5f)) * rect.rect.size;
            var zeroPos = new Vector3(-offset.x, -offset.y, 0);
            vh.AddVert(zeroPos, color, Vector2.zero);

            var positions = ListPool<Vector3>.Get();
            var perRad = Mathf.PI * 2 / pointCount;
            var rotationRad = Mathf.Deg2Rad * rotation;
            
            for (var i = 0; i < pointCount; i++)
            {
                var rad = i * perRad + rotationRad;
                var point = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * (pointDistances[i] * size) + zeroPos;
                positions.Add(point);
            }

            for (var i = 0; i < pointCount; i++)
            {
                positions.Add(positions[i]);
            }

            for (var i = 0; i < pointCount; i++)
            {
                var vertex = positions[i];
                
                var leftIndex = i - 1;
                if (leftIndex < 0)
                {
                    leftIndex = pointCount - 1;
                }

                var leftVertex = positions[leftIndex + pointCount];

                var rightIndex = i + 1;
                if (rightIndex >= pointCount)
                {
                    rightIndex = 0;
                }

                var rightVertex = positions[rightIndex + pointCount];
                
                var leftDir = (leftVertex - vertex).normalized;
                var rightDir = (rightVertex - vertex).normalized;
                var dir = (leftDir + rightDir).normalized;

                var cos = Vector3.Dot(leftDir, rightDir);
                // var the = Mathf.Acos(cos) * 0.5f;
                // var sin = Mathf.Sin(the);
                var sin = Mathf.Sqrt((1 - cos) / 2);
                var length = (borderWidth * size) / sin;

                var zeroDir = zeroPos - vertex;
                if (Vector3.Dot(zeroDir, dir) < 0)
                {
                    dir = -dir;
                }
                
                vertex += dir * length;
                positions[i] = vertex;
            }

            for (var i = 0; i < pointCount; i++)
            {
                vh.AddVert(positions[i], color, new Vector4(borderUV, borderUV, 0, 0));
            }

            var end = pointCount * 2;
            for (var i = pointCount; i < end; i++)
            {
                vh.AddVert(positions[i], color, Vector2.one);
            }

            for (var i = 0; i < pointCount - 1; i++)
            {
                vh.AddTriangle(i + 2, i + 1, 0);
                vh.AddTriangle(i + 2 + pointCount, i + 1 + pointCount, i + 2);
                vh.AddTriangle(i + 1 + pointCount, i + 1, i + 2);
            }
            
            vh.AddTriangle(1, pointCount, 0);
            vh.AddTriangle(1 + pointCount, pointCount + pointCount, 1);
            vh.AddTriangle(pointCount + pointCount, pointCount, 1);
            
            ListPool<Vector3>.Release(positions);
        }
    }
}