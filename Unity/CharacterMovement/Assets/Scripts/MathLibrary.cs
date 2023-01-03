using UnityEngine;

public static class MathLibrary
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
        var toPointProjected = Vector3.Project(toPoint, planeNormal.normalized);

        return point - toPointProjected;
    }
    
    public static void ClampVectorToTargetWithDirection(ref Vector3 current, Vector3 target, Vector3 direction)
    {
        var directionVelocity = Vector3.Project(current, direction);
        var leftVelocity = current - directionVelocity;

        var directionVelocityDot = Vector3.Dot(current, direction);
        var targetDirectionVelocityDot = Vector3.Dot(target, direction);
        var dot = directionVelocityDot * targetDirectionVelocityDot;
        if (dot > 0)
        {
            if(directionVelocityDot > targetDirectionVelocityDot)
            {
                var factor = targetDirectionVelocityDot / directionVelocityDot;
                directionVelocity *= factor;
            }
            
            current = leftVelocity + directionVelocity;
        }
        else if (targetDirectionVelocityDot < 0)
        {
            directionVelocity *= Mathf.Abs(targetDirectionVelocityDot) / directionVelocityDot;
            current = leftVelocity - directionVelocity;
        }
    }

    
    public static float EaseInOut(float time, float duration)
    {
        return -0.5f * (Mathf.Cos(Mathf.PI * time / duration) - 1.0f);;
    }
}

