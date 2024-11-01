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
        
        public override void OnActive(UIBGMaskHandler inHandler)
        {
            base.OnActive(inHandler);
            inHandler.image.texture = texture;
        }

        public override void OnDeactive(UIBGMaskHandler inHandler)
        {
            inHandler.image.texture = null;
            base.OnDeactive(inHandler);
        }
    }
}