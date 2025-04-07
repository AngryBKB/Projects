using System.Collections.Generic;
using Framework.Pool;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core.Game
{
    [DisallowMultipleComponent]
    public class XUIRotate : BaseMeshEffect
    {
        [SerializeField]
        private UIRotateAs rotateAs;

        [SerializeField]
        private UIRotateType rotateType = UIRotateType.UV;

        [SerializeField]
        private float degrees = 0;

        public enum UIRotateAs
        {
            Rect,
            Square,
        }

        public enum UIRotateType
        {
            UV,
            Position,
        }

        public UIRotateAs RotateAs
        {
            get
            {
                return rotateAs;
            }

            set
            {
                if (rotateAs == value)
                {
                    return;
                }

                rotateAs = value;
                graphic.SetVerticesDirty();
            }
        }

        public UIRotateType RotateType
        {
            get
            {
                return rotateType;
            }

            set
            {
                if (rotateType == value)
                {
                    return;
                }

                rotateType = value;
                graphic.SetVerticesDirty();
            }
        }

        public float Degrees
        {
            get
            {
                return degrees;
            }

            set
            {
                if (Mathf.Approximately(degrees, value))
                {
                    return;
                }

                degrees = value;
                graphic.SetVerticesDirty();
            }
        }

        private void ModifyVertices(IList<UIVertex> vertices)
        {
            if (rotateAs == UIRotateAs.Rect)
            {
                ModifyVerticesAsRect(vertices);
            }
            else if (rotateAs == UIRotateAs.Square)
            {
                ModifyVerticesAsSquare(vertices);
            }
        }

        private void ModifyVerticesAsRect(IList<UIVertex> vertices)
        {
            var count = vertices.Count;
            if (count == 0)
            {
                return;
            }

            var center = Vector2.zero;
            if (rotateType == UIRotateType.UV)
            {
                center = new Vector2(0.5f, 0.5f);
            }
            else if (rotateType == UIRotateType.Position)
            {
                center = ((RectTransform) transform).rect.center;
            }

            var radians = Mathf.Deg2Rad * degrees;
            var cos = Mathf.Cos(radians);
            var sin = Mathf.Sin(radians);
            
            for (var i = 0; i < count; i++)
            {
                var vertex = vertices[i];
                if (rotateType == UIRotateType.UV)
                {
                    var uv = vertex.uv0;
                    var uvx = uv.x - center.x;
                    var uvy = uv.y - center.y;

                    uv.x = uvx * cos - uvy * sin + center.x;
                    uv.y = uvy * cos + uvx * sin + center.y;

                    vertex.uv0 = uv;
                }
                else if (rotateType == UIRotateType.Position)
                {
                    var position = vertex.position;
                    var posx = position.x - center.x;
                    var posy = position.y - center.y;

                    position.x = posx * cos - posy * sin + center.x;
                    position.y = posy * cos + posx * sin + center.y;

                    vertex.position = position;
                }

                vertices[i] = vertex;
            }
        }

        private void ModifyVerticesAsSquare(IList<UIVertex> vertices)
        {
            var count = vertices.Count;
            if (count == 0)
            {
                return;
            }

            const int squareCount = 6;
            for (var i = 0; i < count; i += squareCount)
            {
                var center = Vector4.zero;
                for (var j = 0; j < squareCount; j++)
                {
                    var vertex = vertices[j + i];
                    var c = Vector2.zero;
                    if (rotateType == UIRotateType.UV)
                    {
                        c = vertex.uv0;
                    }
                    else if (rotateType == UIRotateType.Position)
                    {
                        c = vertex.position;
                    }

                    if (j == 0)
                    {
                        center = new Vector4(c.x, c.x, c.y, c.y);
                    }
                    else
                    {
                        var x = c.x;
                        if (x < center.x)
                        {
                            center.x = x;
                        }
                        else if (x > center.y)
                        {
                            center.y = x;
                        }

                        var y = c.y;
                        if (y < center.z)
                        {
                            center.z = y;
                        }
                        else if (y > center.w)
                        {
                            center.w = y;
                        }
                    }
                }

                center.x = (center.x + center.y) * 0.5f;
                center.y = (center.z + center.w) * 0.5f;
                
                var radians = Mathf.Deg2Rad * degrees;
                var cos = Mathf.Cos(radians);
                var sin = Mathf.Sin(radians);
                
                for (var j = 0; j < squareCount; j++)
                {
                    var vertex = vertices[j + i];
                    if (rotateType == UIRotateType.UV)
                    {
                        var uv = vertex.uv0;
                        var uvx = uv.x - center.x;
                        var uvy = uv.y - center.y;

                        uv.x = uvx * cos - uvy * sin + center.x;
                        uv.y = uvy * cos + uvx * sin + center.y;

                        vertex.uv0 = uv;
                    }
                    else if (rotateType == UIRotateType.Position)
                    {
                        var position = vertex.position;
                        var posx = position.x - center.x;
                        var posy = position.y - center.y;

                        position.x = posx * cos - posy * sin + center.x;
                        position.y = posy * cos + posx * sin + center.y;

                        vertex.position = position;
                    }

                    vertices[j + i] = vertex;
                }
            }
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive())
            {
                return;
            }

            var vertices = ListPool<UIVertex>.Get();
            vh.GetUIVertexStream(vertices);
            ModifyVertices(vertices);

            vh.Clear();
            vh.AddUIVertexTriangleStream(vertices);
            ListPool<UIVertex>.Release(vertices);
        }
    }
}