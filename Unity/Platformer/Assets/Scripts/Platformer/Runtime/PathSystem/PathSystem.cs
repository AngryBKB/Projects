using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class PathSystem : MonoBehaviour
    {
        [SerializeField]
        private PathType pathType = PathType.Line;

        [SerializeField]
        private bool isLoop;

        [SerializeField]
        private List<PathElement> elements = new List<PathElement>();

        public void Evaluate(int index, float t, out PathPoint point, Space space)
        {
            Evaluate(index, t, out point);
            if (space == Space.World)
            {
                point.position = transform.TransformPoint(point.position);
            }
        }

        public void Evaluate(int index, float t, out float length)
        {
            if (elements == null)
            {
                length = 0;
                return;
            }

            var count = elements.Count;
            if (count < 2)
            {
                length = 0;
                return;
            }

            index = Mathf.Clamp(index, 0, count - 1);
            switch (pathType)
            {
                case PathType.Line:
                    EvaluateLine(index, t, out length);
                    break;
                case PathType.CatmullRom:
                    EvaluateCutmullRom(index, t, out length);
                    break;
                default:
                    length = 0;
                    break;
            }
        }

        public void Evaluate2(int index, float t, out float length)
        {
            if (elements == null)
            {
                length = 0;
                return;
            }
        
            var count = elements.Count;
            if (count < 2)
            {
                length = 0;
                return;
            }
        
            index = Mathf.Clamp(index, 0, count - 1);
            switch (pathType)
            {
                case PathType.Line:
                    EvaluateLine(index, t, out length);
                    break;
                case PathType.CatmullRom:
                    EvaluateCutmullRom2(index, t, out length);
                    break;
                default:
                    length = 0;
                    break;
            }
        }
        
        private void EvaluateCutmullRom2(int index, float t, out float length)
        {
            var count = elements.Count;
            if (count == 2)
            {
                EvaluateLine(index, t, out length);
                return;
            }
            
            EvaluateCutmullRomElements(elements, index, isLoop, out var p0, out var p1, out var p2, out var p3, out var end);
        
            if (end)
            {
                length = 0;
            }
            else
            {
                Math.CatmullRom2(t, p0.position, p1.position, p2.position, p3.position, out var len);
                length = Vector3.Magnitude(len);
            }
        }

        private void Evaluate(int index, float t, out PathPoint point)
        {
            if (elements == null)
            {
                point = PathPoint.zero;
                return;
            }

            var count = elements.Count;
            if (count == 0)
            {
                point = PathPoint.zero;
                return;
            }

            if (count == 1)
            {
                point = new PathPoint(elements[0].position);
                return;
            }

            t = Mathf.Clamp01(t);
            index = Mathf.Clamp(index, 0, count - 1);
            switch (pathType)
            {
                case PathType.Line:
                    EvaluateLine(index, t, out point);
                    break;
                case PathType.CatmullRom:
                    EvaluateCutmullRom(index, t, out point);
                    break;
                default:
                    point = PathPoint.zero;
                    break;
            }
        }

        private void EvaluateLine(int index, float t, out PathPoint point)
        {
            EvaluateLineElements(elements, index, isLoop, out var p0, out var p1, out var end);
            if (end)
            {
                point.position = p0.position;
                point.forward = Vector3.Normalize(p0.position - p1.position);
            }
            else
            {
                point.position = Vector3.LerpUnclamped(p0.position, p1.position, t);
                point.forward = Vector3.Normalize(p1.position - p0.position);
            }
        }
        
        private void EvaluateLine(int index, float t, out float length)
        {
            EvaluateLineElements(elements, index, isLoop, out var p0, out var p1, out var end);
            if (end)
            {
                length = 0;
            }
            else
            {
                length = Vector3.Distance(p0.position, Vector3.LerpUnclamped(p0.position, p1.position, t));
            }
        }

        private static void EvaluateLineElements(List<PathElement> elements, int index, bool loop, out PathElement p0, out PathElement p1, out bool end)
        {
            end = false;
            if (index == elements.Count - 1)
            {
                if (loop)
                {
                    p0 = elements[index];
                    p1 = elements[0];
                }
                else
                {
                    p0 = elements[index];
                    p1 = elements[index - 1];
                    end = true;
                }
            }
            else
            {
                p0 = elements[index];
                p1 = elements[index + 1];
            }
        }

        private void EvaluateCutmullRom(int index, float t, out PathPoint point)
        {
            var count = elements.Count;
            if (count == 2)
            {
                EvaluateLine(index, t, out point);
                return;
            }

            EvaluateCutmullRomElements(elements, index, isLoop, out var p0, out var p1, out var p2, out var p3, out var end);
            if (end)
            {
                t = 1;
            }
            
            Math.CatmullRom(t, p0.position, p1.position, p2.position, p3.position, out point.position, out point.forward);
        }

        private void EvaluateCutmullRom(int index, float t, out float length)
        {
            var count = elements.Count;
            if (count == 2)
            {
                EvaluateLine(index, t, out length);
                return;
            }
            
            EvaluateCutmullRomElements(elements, index, isLoop, out var p0, out var p1, out var p2, out var p3, out var end);

            if (end)
            {
                length = 0;
            }
            else
            {
                Math.CatmullRom(t, p0.position, p1.position, p2.position, p3.position, out var len);
                length = Vector3.Magnitude(len);
            }
        }

        private static void EvaluateCutmullRomElements(List<PathElement> elements, int index, bool loop, out PathElement p0, out PathElement p1, out PathElement p2, out PathElement p3, out bool end)
        {
            end = false;
            var count = elements.Count;
            if (index == 0)
            {
                p1 = elements[0];
                p0 = loop ? elements[count - 1] : p1;
                p2 = elements[1];
                p3 = elements[2];
            }
            else if (index == count - 2)
            {
                p0 = elements[index - 1];
                p1 = elements[index];
                p2 = elements[index + 1];
                p3 = loop ? elements[0] : p2;
            }
            else if (index == count - 1)
            {
                if (loop)
                {
                    p0 = elements[index - 1];
                    p1 = elements[index];
                    p2 = elements[0];
                    p3 = elements[1];
                }
                else
                {
                    p0 = elements[index - 2];
                    p1 = elements[index - 1];
                    p2 = elements[index];
                    p3 = p2;
                    end = true;
                }
            }
            else
            {
                p0 = elements[index - 1];
                p1 = elements[index];
                p2 = elements[index + 1];
                p3 = elements[index + 2];
            }
        }
        
        public List<PathElement> GetElements()
        {
            return elements;
        }

        public int GetCount()
        {
            return elements.Count;
        }

        public bool GetIsLoop()
        {
            return isLoop;
        }

        private void OnDrawGizmos()
        {
            if (elements == null)
            {
                return;
            }

            var count = elements.Count;
            if (count < 2)
            {
                return;
            }

            var prevPoint = new PathPoint(Vector3.negativeInfinity);
            Gizmos.color = Color.yellow;
            for (var i = 0; i < count; i++)
            {
                for (var j = 0f; j <= 1f; j += 0.025f)
                {
                    Evaluate(i, j, out var point, Space.World);
                    if (prevPoint != point && prevPoint.position != Vector3.negativeInfinity)
                    {
                        Gizmos.DrawLine(prevPoint.position, point.position);
                    }

                    // var up = Vector3.Cross(point.forward, Vector3.right);
                    // if (Math.IsZero(up))
                    // {
                    //     up = Vector3.Cross(point.forward, Vector3.back);
                    // }
                    //
                    // var q = Quaternion.AngleAxis(90, up);
                    // var right = q * point.forward;
                    // //var right = Vector3.Cross(up, point.forward);
                    // var qua = Quaternion.LookRotation(right, up);
                    // UnityEditor.Handles.ArrowHandleCap(0, point.position, qua, 0.4f, EventType.Repaint);

                    prevPoint = point;
                }
            }
        }
    }
}
