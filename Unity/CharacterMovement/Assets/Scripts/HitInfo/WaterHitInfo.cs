using UnityEngine;

public struct WaterHitInfo
{
    public float submergence;
    public Collider collider;
    public float lastSubmergence;

    public void Save()
    {
        lastSubmergence = submergence;
    }
    
    public void Clear()
    {
        submergence = 0;
        collider = null;
    }
}