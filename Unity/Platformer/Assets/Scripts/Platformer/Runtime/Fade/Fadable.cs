using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class Fadable : MonoBehaviour, IFadable
    {
        [SerializeField]
        protected float fadeAlpha = 0.2f;

        [SerializeField]
        protected float fadeInTime = 0.2f;

        [SerializeField]
        protected float fadeOutTime = 0.15f;
        
        protected readonly List<Renderer> renderers = new List<Renderer>();

        protected int flag;
        protected float alpha = 1;
        protected float fadeInVelocity;
        protected float fadeOutVelocity;

        protected virtual void Start()
        {
            gameObject.GetComponentsInChildren(renderers);
        }

        protected virtual void LateUpdate()
        {
            if (flag == 0 && alpha < 1)
            {
                alpha = Mathf.SmoothDamp(alpha, 1, ref fadeOutVelocity, fadeOutTime);
                UpdateMaterial();
            }
            
            flag = 0;
        }

        public virtual void FadeIn()
        {
            if (flag == 0 && Mathf.Approximately(alpha, 1))
            {
                fadeInVelocity = 0;
            }

            alpha = Mathf.SmoothDamp(alpha, fadeAlpha, ref fadeInVelocity, fadeInTime);
            UpdateMaterial();
            flag = 1;
            fadeOutVelocity = 0;
        }

        public virtual void FadeOut()
        {
            
        }

        protected virtual void UpdateMaterial()
        {
            
        }
    }
}