using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class FadeManager : MonoBehaviour
    {
        private static FadeManager instance;
        
        private readonly Dictionary<int, Fade> fades = new Dictionary<int, Fade>();

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            
        }

        public void Fade(Collider c)
        {
            var id = c.GetInstanceID();
            if (!fades.TryGetValue(id, out var fade))
            {
                fade = new Fade(c);
                fades.Add(id, fade);
            }

            fade.flag = 1;
        }

        public FadeManager Get()
        {
            return instance;
        }
    }

    public class Fade
    {
        public readonly int id;
        public readonly Collider collider;
        public readonly Renderer[] renderers;
        public int flag;

        public Fade(Collider collider)
        {
            this.collider = collider;
            id = collider.GetInstanceID();
            renderers = collider.GetComponentsInChildren<Renderer>();
        }
    }
}