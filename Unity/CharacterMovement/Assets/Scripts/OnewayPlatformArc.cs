using UnityEngine;

public class OnewayPlatformArc : MonoBehaviour
{
    public const float DefaultSurfaceArc = 180;

    [SerializeField]
    private float surfaceArc = DefaultSurfaceArc;

    public float GetSurfaceArc()
    {
        return surfaceArc;
    }

    public static bool CheckLandingArc(Vector3 direction, Vector3 surface, float arc)
    {
        var angle = Vector3.Angle(direction, surface);
        return angle <= arc / 2;
    }
}