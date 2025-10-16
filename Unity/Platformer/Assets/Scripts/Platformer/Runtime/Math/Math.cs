using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public static class Math
    {
        /// <summary>
        /// Returns the direction adjusted to be tangent to a specified surface normal relatively to given up axis.
        /// </summary>
        /// <param name="direction">The direction to be adjusted.</param>
        /// <param name="normal">The surface normal.</param>
        /// <param name="up">The given up-axis.</param>
        public static Vector3 GetTangent(Vector3 direction, Vector3 normal, Vector3 up)
        {
            var right = Vector3.Cross(direction, up);
            var tangent = Vector3.Cross(normal, right);

            return Vector3.Normalize(tangent);
        }

        /// <summary>
        /// Projects a given point onto the plane defined by plane origin and plane normal.
        /// </summary>
        /// <param name="point">The point to be projected.</param>
        /// <param name="planeOrigin">A point on the plane.</param>
        /// <param name="planeNormal">The plane normal.</param>
        public static Vector3 ProjectPointOnPlane(Vector3 point, Vector3 planeOrigin, Vector3 planeNormal)
        {
            var toPoint = point - planeOrigin;
            var toPointProjected = Vector3.Project(toPoint, planeNormal);

            return point - toPointProjected;
        }

        public static Vector3 FindClosestPointOnLine(Vector3 point, Vector3 pointA, Vector3 pointB)
        {
            var line1 = pointB - pointA;
            var line1Sqr = Vector3.SqrMagnitude(line1);
            if (IsZero(line1Sqr))
            {
                return Vector3.zero;
            }
            
            var line2 = point - pointA;
            var line1Nor = line1 / Mathf.Sqrt(line1Sqr);
            var dot = Vector3.Dot(line2, line1Nor);
            return pointA + line1Nor * dot;
        }
        
        public static Vector3 FindClosestPointOnSegment(Vector3 point, Vector3 pointA, Vector3 pointB, out float overstep)
        {
            var line1 = pointB - pointA;
            var line1Sqr = Vector3.SqrMagnitude(line1);
            if (IsZero(line1Sqr))
            {
                overstep = 0;
                return Vector3.zero;
            }
            
            var line2 = point - pointA;
            var line1Mag = Mathf.Sqrt(line1Sqr);
            var line1Nor = line1 / line1Mag;
            var dot = Vector3.Dot(line2, line1Nor);
            if (dot > 0)
            {
                if (dot > line1Mag)
                {
                    overstep = dot - line1Mag;
                    return pointB;
                }

                overstep = 0;
                return pointA + line1Nor * dot;
            }

            overstep = dot;
            return pointA;
        }
        
        private struct WX
        {
            public float w;
            public float x;
        }

        private static readonly List<WX> wxs = new List<WX>(5)
        {
            new WX() { w = 0.5688888888888889f, x = 0f },
            new WX() { w = 0.4786286704993665f, x = -0.5384693101056831f },
            new WX() { w = 0.4786286704993665f, x = 0.5384693101056831f },
            new WX() { w = 0.2369268850561891f, x = -0.9061798459386640f },
            new WX() { w = 0.2369268850561891f, x = 0.9061798459386640f },
        };

        public static void CatmullRom(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, out Vector3 position, out Vector3 tangent)
        {
            var a =  p1;
            var b = (p2 - p0) * 0.5f;
            var c = (2 * p0 - 5 * p1 + 4 * p2 - p3) * 0.5f;
            var d = (-p0 + 3 * p1 - 3 * p2 + p3) * 0.5f;
            var tt = t * t;
            var ttt = tt * t;

            position = a + b * t + c * tt + d * ttt;
            tangent = b + c * (2 * t) + d * (3 * tt);
        }

        public static void CatmullRom(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, out Vector3 length)
        {
            var b = (p2 - p0) * 0.5f;
            var c = (2 * p0 - 5 * p1 + 4 * p2 - p3) * 0.5f;
            var d = (-p0 + 3 * p1 - 3 * p2 + p3) * 0.5f;
    
            length = Vector3.zero;
            
            //https://blog.csdn.net/liuerin/article/details/107225174
            var iteration = wxs.Count;
            for (var i = 0; i < iteration; i++)
            {
                var wx = wxs[i];
                var x = (wx.x * 0.5f + 0.5f) * t;
                var t0 = b + c * (2 * x) + d * (3 * x * x);
                length += wx.w * t0;
            }

            length *= 0.5f * t;
        }
        
        public static void CatmullRom2(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, out Vector3 length)
        {
            var c = (2 * p0 - 5 * p1 + 4 * p2 - p3) * 0.5f;
            var d = (-p0 + 3 * p1 - 3 * p2 + p3) * 0.5f;
    
            length = Vector3.zero;
            var iteration = wxs.Count;
            for (var i = 0; i < iteration; i++)
            {
                var wx = wxs[i];
                var x = wx.x * 0.5f + 0.5f;
                var t0 = c * (2 * x) + d * (6 * x * x * t);
                length += wx.w * t0;
            }

            length *= 0.5f;
        }

        public static float EaseInOut(float time, float duration)
        {
            return -0.5f * (Mathf.Cos(Mathf.PI * time / duration) - 1.0f);
        }

        public static float EaseInOut(float percent)
        {
            percent = Mathf.Clamp01(percent);
            return 3 * Mathf.Pow(percent, 2) - 2 * Mathf.Pow(percent, 3);
        }

        public static bool IsZero(float value)
        {
            const double min = 9.999999747378752E-06;
            return value > -min && value < min;
        }

        public static bool IsNotZero(float value)
        {
            const double min = 9.999999747378752E-06;
            return value <= -min || value >= min;
        }

        public static bool IsZero(in Vector2 value)
        {
            return Vector2.SqrMagnitude(value) < 9.999999747378752E-06;
        }
        
        public static bool IsNotZero(in Vector2 value)
        {
            return Vector2.SqrMagnitude(value) >= 9.999999747378752E-06;
        }

        public static bool IsZero(in Vector3 value)
        {
            return Vector3.SqrMagnitude(value) < 9.999999747378752E-06;
        }
        
        public static bool IsNotZero(in Vector3 value)
        {
            return Vector3.SqrMagnitude(value) >= 9.999999747378752E-06;
        }

        public static float ClampMagnitude(float value, float maxValue)
        {
            if (maxValue > 0)
            {
                if (value >= 0)
                {
                    if (value > maxValue)
                    {
                        value = maxValue;
                    }
                }
                else if (-value > maxValue)
                {
                    value = -maxValue;
                }
            }
            else
            {
                value = 0;
            }
            
            return value;
        }
    }
}


