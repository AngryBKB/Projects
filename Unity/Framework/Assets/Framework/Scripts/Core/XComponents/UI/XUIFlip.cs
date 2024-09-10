using System.Collections.Generic;
using Framework.Pool;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public class XUIFlip : BaseMeshEffect
    {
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

        private void ModifyVertices(IList<UIVertex> vertices)
        {
            if (!horizontal && !vertical)
            {
                return;
            }

            var count = vertices.Count;
            for (var i = 0; i < count; i++)
            {
                var vertex = vertices[i];
                if (flipType == UIFlipType.UV)
                {
                    var uv = vertex.uv0;
                    if (horizontal)
                    {
                        uv[0] += (0.5f - uv[0]) * 2;
                    }

                    if (vertical)
                    {
                        uv[1] += (0.5f - uv[1]) * 2;
                    }

                    vertex.uv0 = uv;
                }
                else if (flipType == UIFlipType.Position)
                {
                    var center = ((RectTransform)(transform)).rect.center;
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

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive())
            {
                return;
            }
            
            var vertices = ListPool<UIVertex>.Get(vh.currentVertCount);
            vh.GetUIVertexStream(vertices);
            ModifyVertices(vertices);

            vh.Clear();
            vh.AddUIVertexTriangleStream(vertices);
            ListPool<UIVertex>.Release(vertices);
        }
    }
}