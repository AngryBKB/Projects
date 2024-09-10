using System.Collections.Generic;
using Framework.Pool;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public class XUIRotate : BaseMeshEffect {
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

        private void ModifyVertices(IList<UIVertex> vertices)
        {
            var count = vertices.Count;
            var rectCenter = ((RectTransform)(transform)).rect.center;
            for (var i = 0; i < count; i += 6)
            {
                var vertex = vertices[i];
                var radians = Mathf.Deg2Rad * degrees;
                var cos = Mathf.Cos(radians);
                var sin = Mathf.Sin(radians);
                
                if (rotateType == UIRotateType.UV)
                {
                    var uv = vertex.uv0;
                    var center = Vector2.zero;
                    if (rotateAs == UIRotateAs.Rect) {
                        center = rectCenter;
                    }
                    else if (rotateAs == UIRotateAs.Square) {
                        center = new Vector2(0.5f, 0.5f);
                    }

                    var uvx = uv[0] -center.x;
                    var uvy = uv[1] - center.y;
                    
                    uv[0] = uvx * cos - uvy * sin + center.x;
                    uv[1] = uvy * cos + uvx * sin + center.y;

                    vertex.uv0 = uv;
                }
                else if (rotateType == UIRotateType.Position)
                {
                    var center = Vector2.zero;
                    if (rotateAs == UIRotateAs.Rect) {
                        center = rectCenter;
                    }
                    else if (rotateAs == UIRotateAs.Square) {
                        center = new Vector2(0.5f, 0.5f);
                    }
                    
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

        private void ModifyVerticesAsRect(IList<UIVertex> vertices)
        {
            var count = vertices.Count;
            var center = ((RectTransform)(transform)).rect.center;
            for (var i = 0; i < count; i++)
            {
                var vertex = vertices[i];
                var radians = Mathf.Deg2Rad * degrees;
                var cos = Mathf.Cos(radians);
                var sin = Mathf.Sin(radians);
                
                if (rotateType == UIRotateType.UV)
                {
                    var uv = vertex.uv0;
                    var uvx = uv[0] - center.x;
                    var uvy = uv[1] - center.y;
                    
                    uv[0] = uvx * cos - uvy * sin + center.x;
                    uv[1] = uvy * cos + uvx * sin + center.y;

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
            for (var i = 0; i < count; i += 6)
            {
                var center = new Vector4(0, 0, 0, 0);
                for (var j = i; j < 6; j++)
                {
                    var v = vertices[j];
                    if (rotateType == UIRotateType.UV) {
                        var uv = v.uv0;
                        if (j == i) {
                            center.x = uv[0];
                            center.y = uv[1];
                            center.z = uv[0];
                            center.w = uv[1];
                        }
                        else {
                            
                        }
                    }
                }
                
                var vertex = vertices[i];
                var radians = Mathf.Deg2Rad * degrees;
                var cos = Mathf.Cos(radians);
                var sin = Mathf.Sin(radians);
                
                if (rotateType == UIRotateType.UV)
                {
                    var uv = vertex.uv0;
   
                    
                    var uvx = uv[0] -center.x;
                    var uvy = uv[1] - center.y;
                    
                    uv[0] = uvx * cos - uvy * sin + center.x;
                    uv[1] = uvy * cos + uvx * sin + center.y;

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