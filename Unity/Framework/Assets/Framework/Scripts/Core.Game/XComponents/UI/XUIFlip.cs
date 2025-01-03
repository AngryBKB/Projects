using System.Collections.Generic;
using Framework.Pool;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core.Game
{
    [DisallowMultipleComponent]
    public class XUIFlip : BaseMeshEffect
    {
        [SerializeField]
        private UIFlipAs flipAs = UIFlipAs.Rect;

        [SerializeField]
        private UIFlipType flipType = UIFlipType.UV;

        [SerializeField]
        private bool horizontal = false;

        [SerializeField]
        private bool vertical = false;

        public enum UIFlipType
        {
            UV,
            Position,
        }

        public enum UIFlipAs
        {
            Rect,
            Square,
        }

        public UIFlipAs FlipAs
        {
            get
            {
                return flipAs;
            }
            set
            {
                if (flipAs == value)
                {
                    return;
                }

                flipAs = value;
                graphic.SetVerticesDirty();
            }
        }

        public UIFlipType FlipType
        {
            get
            {
                return flipType;
            }
            set
            {
                if (flipType == value)
                {
                    return;
                }

                flipType = value;
                graphic.SetVerticesDirty();
            }
        }

        public bool Horizontal
        {
            get
            {
                return horizontal;
            }

            set
            {
                if (horizontal == value)
                {
                    return;
                }

                horizontal = value;
                graphic.SetVerticesDirty();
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
                if (vertical == value)
                {
                    return;
                }

                vertical = value;
                graphic.SetVerticesDirty();
            }
        }

        private void ModifyVertices(IList<UIVertex> vertices)
        {
            if (!horizontal && !vertical)
            {
                return;
            }

            if (flipAs == UIFlipAs.Rect)
            {
                ModifyVerticesAsRect(vertices);
            }
            else if (flipAs == UIFlipAs.Square)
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
            if (flipType == UIFlipType.UV)
            {
                center = new Vector2(0.5f, 0.5f);
            }
            else if (flipType == UIFlipType.Position)
            {
                center = ((RectTransform) transform).rect.center;
            }

            for (var i = 0; i < count; i++)
            {
                var vertex = vertices[i];
                if (flipType == UIFlipType.UV)
                {
                    var uv = vertex.uv0;
                    if (horizontal)
                    {
                        uv.x += (center.x - uv.x) * 2;
                    }

                    if (vertical)
                    {
                        uv.y += (center.y - uv.y) * 2;
                    }

                    vertex.uv0 = uv;
                }
                else if (flipType == UIFlipType.Position)
                {
                    var position = vertex.position;
                    if (horizontal)
                    {
                        position.x += (center.x - position.x) * 2;
                    }

                    if (vertical)
                    {
                        position.y += (center.y - position.y) * 2;
                    }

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
                    if (flipType == UIFlipType.UV)
                    {
                        c = vertex.uv0;
                    }
                    else if (flipType == UIFlipType.Position)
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
                for (var j = 0; j < squareCount; j++)
                {
                    var vertex = vertices[j + i];
                    if (flipType == UIFlipType.UV)
                    {
                        var uv = vertex.uv0;
                        if (horizontal)
                        {
                            uv.x += (center.x - uv.x) * 2;
                        }

                        if (vertical)
                        {
                            uv.y += (center.y - uv.y) * 2;
                        }

                        vertex.uv0 = uv;
                    }
                    else if (flipType == UIFlipType.Position)
                    {
                        var position = vertex.position;
                        if (horizontal)
                        {
                            position.x += (center.x - position.x) * 2;
                        }

                        if (vertical)
                        {
                            position.y += (center.y - position.y) * 2;
                        }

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