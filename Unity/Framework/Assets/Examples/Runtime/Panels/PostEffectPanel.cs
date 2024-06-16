using Framework.Core;
using UnityEngine.UI;

namespace Examples
{
    public class PostEffectPanel : UIBase
    {
        private CameraEffect grayEffect;
        private CameraEffect blurEffect;
        
        protected override void OnInit()
        {
            var btn = transform.Find("closeBtn").GetComponent<XButton>();
            btn.AddListener(CloseUI);

            grayEffect = GetComponent<GrayCameraEffect>();
            blurEffect = GetComponent<BlurCameraEffect>();

            var toggle = transform.Find("effects/gray").GetComponent<Toggle>();
            grayEffect.enabled = toggle.isOn;
            toggle.onValueChanged.AddListener(isOn =>
            {
                grayEffect.enabled = isOn;
            });
            
            toggle = transform.Find("effects/blur").GetComponent<Toggle>();
            blurEffect.enabled = toggle.isOn;
            toggle.onValueChanged.AddListener(isOn =>
            {
                blurEffect.enabled = isOn;
            });
        }
    }
}