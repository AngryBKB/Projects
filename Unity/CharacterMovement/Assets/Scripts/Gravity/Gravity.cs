using System.Collections.Generic;
using UnityEngine;

public class Gravity : MonoBehaviour
{
    private readonly List<GravitySource> gravitySources = new List<GravitySource>();

    public Vector3 GetGravity(Vector3 position)
    {
        var gravity = Vector3.zero;
        foreach (var source in gravitySources)
        {
            gravity += source.GetGravity(position);
        }
        
        return gravity;
    }

    public virtual Vector3 GetGravity(Vector3 position, Vector3 defaultGravity)
    {
        if (gravitySources.Count == 0)
        {
            return defaultGravity;
        }

        return GetGravity(position);
    }

    public virtual void RegisterGravitySource(GravitySource source)
    {
        gravitySources.Add(source);
    }

    public virtual void UnregisterGravitySource(GravitySource source)
    {
        gravitySources.Remove(source);
    }
}