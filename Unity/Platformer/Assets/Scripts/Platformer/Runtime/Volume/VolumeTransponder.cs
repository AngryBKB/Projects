using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public class VolumeTransponder : MonoBehaviour
    {
        private bool TryFindVolume(out Volume volume)
        {
            var parent = transform;
            while (parent != null)
            {
                if (parent.TryGetComponent(out volume) && volume.enabled)
                {
                    return true;
                }

                parent = transform.parent;
            }

            volume = null;
            return false;
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (TryFindVolume(out var volume))
            {
                volume.TriggerEnter(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (TryFindVolume(out var volume))
            {
                volume.TriggerExit(other);
            }
        }
    }
}