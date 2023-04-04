using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    public class Actor : MonoBehaviour
    {
        private readonly List<PhysicsVolume> physicsVolumes = new List<PhysicsVolume>(); 
        protected PhysicsVolume physicsVolume;
    
        public delegate void OnPhysicsVolumeChangedDelegate(PhysicsVolume prevPhysicsVolume);
    
        public event OnPhysicsVolumeChangedDelegate onPhysicsVolumeChangedEvent;
        
        public PhysicsVolume GetPhysicsVolume()
        {
            return physicsVolume;
        }
        
        public void EnterPhysicsVolume(PhysicsVolume enterPhysicsVolume)
        {
            physicsVolumes.Add(enterPhysicsVolume);
            if (physicsVolume == null || enterPhysicsVolume.GetPriority() > physicsVolume.GetPriority())
            {
                var prevPhysicsVolume = physicsVolume;
                physicsVolume = enterPhysicsVolume;
                OnPhysicsVolumeChanged();
                onPhysicsVolumeChangedEvent?.Invoke(prevPhysicsVolume);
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
                
                OnPhysicsVolumeChanged();
                onPhysicsVolumeChangedEvent?.Invoke(exitPhysicsVolume);
            }
        }
        
        protected virtual void OnPhysicsVolumeChanged()
        {
            
        }
    }
}
