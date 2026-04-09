using UnityEngine;

namespace Examples
{
    public class UIBGMaskTexture : UIBGMaskColor
    {
        [SerializeField]
        protected Texture texture;

        public UIBGMaskTexture()
        {
            color = Color.white;
        }
        
        public override void OnActive()
        {
            base.OnActive();
            handler.image.texture = texture;
        }

        public override void OnDeactive()
        {
            handler.image.texture = null;
            base.OnDeactive();
        }
    }
}