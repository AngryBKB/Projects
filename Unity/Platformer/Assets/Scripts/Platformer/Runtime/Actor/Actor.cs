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
    
        public event OnPhysicsVolumeChangedDelegate OnPhysicsVolumeChangedEvent;

        protected virtual void Awake()
        {
        }

        protected virtual void Start()
        {
            
        }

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
                OnPhysicsVolumeChangedEvent?.Invoke(prevPhysicsVolume);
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
                OnPhysicsVolumeChangedEvent?.Invoke(exitPhysicsVolume);
            }
        }
        
        protected virtual void OnPhysicsVolumeChanged()
        {
            
        }
        
        public virtual Vector3 GetPosition()
        {
            return transform.position;
        }

        public virtual void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public virtual Quaternion GetRotation()
        {
            return transform.rotation;
        }

        public virtual void SetRotation(Quaternion rotation)
        {
            transform.rotation = rotation;
        }
        
        public virtual void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
        }

        protected virtual void OnDestroy()
        {
            
        }
    }
}
