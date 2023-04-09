using UnityEngine;

namespace Platformer.Example
{
    public class ParticleDestroyer : MonoBehaviour
    {
        private ParticleSystem particle;

        private void Start()
        {
            particle = GetComponent<ParticleSystem>();
            particle.Play(true);
        }

        private void Update()
        {
            if (particle.IsAlive())
            {
                return;
            }

            Destroy(gameObject);
        }
    }
}