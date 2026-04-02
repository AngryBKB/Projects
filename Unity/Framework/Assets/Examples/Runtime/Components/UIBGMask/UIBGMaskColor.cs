using UnityEngine;

namespace Examples
{
    public class UIBGMaskColor : UIBGMask
    {
        [SerializeField]
        protected  Color color = new Color(0f, 0f, 0f, 0.6f);

        public override void OnActive()
        {
            base.OnActive();
            handler.image.color = color;
        }
    }
}