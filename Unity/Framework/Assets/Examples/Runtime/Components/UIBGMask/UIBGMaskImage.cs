using UnityEngine;

namespace Examples
{
    public class UIBGMaskImage : UIBGMaskColor
    {
        [SerializeField]
        protected Texture texture;

        public UIBGMaskImage()
        {
            color = Color.white;
        }
        
        public override void OnActive(UIBGMaskHandler handler)
        {
            base.OnActive(handler);
            handler.image.texture = texture;
        }

        public override void OnDeactive(UIBGMaskHandler handler)
        {
            handler.image.texture = null;
            base.OnDeactive(handler);
        }
    }
}