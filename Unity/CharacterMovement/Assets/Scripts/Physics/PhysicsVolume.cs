using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PhysicsVolume : MonoBehaviour
{
    [SerializeField]
    private int priority;

    [SerializeField]
    private float friction;

    [SerializeField]
    private bool waterVolume;
    
    protected virtual void OnTriggerEnter(Collider other)
    {
        var actor = other.GetComponent<Actor>();
        if (actor)
        {
            actor.EnterPhysicsVolume(this);
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        var actor = other.GetComponent<Actor>();
        if (actor != null)
        {
            actor.ExitPhysicsVolume(this);
        }
    }

    public float GetFriction()
    {
        return friction;
    }

    public int GetPriority()
    {
        return priority;
    }

    public bool GetWaterVolume()
    {
        return waterVolume;
    }
}