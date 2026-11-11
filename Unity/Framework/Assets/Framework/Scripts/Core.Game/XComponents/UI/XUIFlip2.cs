using UnityEngine;
using Framework.Pool;
using UnityEngine.UI;

namespace Framework.Core.Game {
    public class UIFlip2 : BaseMeshEffect {
        [SerializeField]
        private bool horizontal;
        
        [SerializeField]
        private bool vertical;

        public bool Horizontal
        {
            get
            {
                return horizontal;
            }
            set
            {
                horizontal = value;
                if (graphic != null)
                {
                    graphic.SetVerticesDirty();
                }
            }
        }
        
        public bool Vertical
        {
            get
            {
                return vertical;
            }
            set
            {
                vertical = value;
                if (graphic != null)
                {
                    graphic.SetVerticesDirty();
                }
            }
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive())
            {
                return;
            }

            var vertexes = ListPool.Get<UIVertex>();
            try
            {
                vh.GetUIVertexStream(vertexes);

                var count = vertexes.Count;
                if (count == 0)
                {
                    return;
                }

                if (!horizontal && !vertical)
                {
                    return;
                }

                var minUV = vertexes[0].uv0;
                var maxUV = minUV;
                for (var i = 1; i < count; i++)
                {
                    var vertex = vertexes[i];
                    var x = vertex.uv0[0];
                    if (x < minUV.x)
                    {
                        minUV.x = x;
                    }
                    else if (x > maxUV.x)
                    {
                        maxUV.x = x;
                    }

                    var y = vertex.uv0[1];
                    if (y < minUV.y)
                    {
                        minUV.y = y;
                    }
                    else if (y > maxUV.y)
                    {
                        maxUV.y = y;
                    }
                }

                var deltaX = maxUV.x - minUV.x;
                var deltaY = maxUV.y - minUV.y;
                for (var i = 0; i < count; i++)
                {
                    var vertex = vertexes[i];
                    var uv = vertex.uv0;

                    if (horizontal)
                    {
                        uv.x = Mathf.Lerp(maxUV.x, minUV.x, (uv.x - minUV.x) / deltaX);
                    }

                    if (vertical)
                    {
                        uv.y = Mathf.Lerp(maxUV.y, minUV.y, (uv.y - minUV.y) / deltaY);
                    }

                    vertex.uv0 = uv;

                    vertexes[i] = vertex;
                }

                vh.Clear();
                vh.AddUIVertexTriangleStream(vertexes);
            }

            finally
            {
                ListPool.Release(vertexes);
            }
        }
    }
}