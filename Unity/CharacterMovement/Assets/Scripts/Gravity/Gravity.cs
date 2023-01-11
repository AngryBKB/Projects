using System.Collections.Generic;
using UnityEngine;

public class Gravity : MonoBehaviour
{
    [SerializeField]
    private Vector3 defaultGravity = new Vector3(0, -9.81f, 0);
    
    private readonly List<GravityZone> gravityZones = new List<GravityZone>();

    public virtual Vector3 GetGravity(Vector3 position)
    {
        if (gravityZones.Count == 0)
        {
            return defaultGravity;
        }
        
        var gravity = Vector3.zero;
        foreach (var zone in gravityZones)
        {
            gravity += zone.GetGravity(position);
        }
        
        return gravity;
    }

    public virtual void RegisterGravityZone(GravityZone zone)
    {
        gravityZones.Add(zone);
    }

    public virtual void UnregisterGravityZone(GravityZone zone)
    {
        gravityZones.Remove(zone);
    }
}