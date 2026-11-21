using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class Gravity : MonoBehaviour
    {
        [SerializeField]
        private Vector3 defaultGravity = new Vector3(0, -9.81f, 0);
        
        private readonly List<GravityVolume> gravityVolumes = new List<GravityVolume>();
    
        public virtual Vector3 GetGravity(Vector3 position, Quaternion rotation)
        {
            if (gravityVolumes.Count == 0)
            {
                return defaultGravity;
            }

            var gravity = Vector3.zero;
            foreach (var volume in gravityVolumes)
            {
                if (volume == null)
                {
                    continue;   // 防御：兜住 volume 侧 OnDestroy 兜底前的 fake-null 窗口
                }

                gravity += volume.GetGravity(position, rotation);
            }

            return gravity;
        }
    
        public virtual void Register(GravityVolume volume)
        {
            gravityVolumes.Add(volume);
        }
    
        public virtual void Unregister(GravityVolume volume)
        {
            gravityVolumes.Remove(volume);
        }

        public List<GravityVolume> GetGravityVolumes()
        {
            return gravityVolumes;
        }
    }
}
