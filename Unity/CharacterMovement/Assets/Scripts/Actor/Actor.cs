using System.Collections.Generic;
using UnityEngine;

public class Actor : MonoBehaviour
{
    private readonly List<PhysicsVolume> physicsVolumes = new List<PhysicsVolume>(); 
    protected PhysicsVolume physicsVolume;

    public void EnterPhysicsVolume(PhysicsVolume enterPhysicsVolume)
    {
        physicsVolumes.Add(enterPhysicsVolume);
        if (physicsVolume == null || enterPhysicsVolume.GetPriority() > physicsVolume.GetPriority())
        {
            physicsVolume = enterPhysicsVolume;
            OnPhysicsVolumeChange();
        }
    }

    public void ExitPhysicsVolume(PhysicsVolume exitPhysicsVolume)
    {
        physicsVolumes.Remove(exitPhysicsVolume);
        if (physicsVolume == exitPhysicsVolume)
        {
            if (physicsVolumes.Count > 0)
            {
                physicsVolume = physicsVolumes[0];
                for (var i = 1; i < physicsVolumes.Count; i++)
                {
                    if (physicsVolumes[i].GetPriority() > physicsVolume.GetPriority())
                    {
                        physicsVolume = physicsVolumes[i];
                    }
                }
            }
            else
            {
                physicsVolume = null;
            }
            
            OnPhysicsVolumeChange();
        }
    }
    
    protected virtual void OnPhysicsVolumeChange()
    {
        
    }
}