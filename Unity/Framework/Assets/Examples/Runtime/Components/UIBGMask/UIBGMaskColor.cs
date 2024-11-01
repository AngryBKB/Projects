using UnityEngine;

namespace Examples
{
    public class UIBGMaskColor : UIBGMask
    {
        [SerializeField]
        protected  Color color = new Color(0f, 0f, 0f, 0.6f);

        public override void OnActive(UIBGMaskHandler inHandler)
        {
            base.OnActive(inHandler);
            inHandler.image.color = color;
        }
    }
}