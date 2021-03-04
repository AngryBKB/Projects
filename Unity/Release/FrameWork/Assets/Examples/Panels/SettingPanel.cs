using Framework.Core;
using UnityEngine.UI;

namespace Examples
{
    public class SettingPanel : Panel
    {
        private XButton closeBtn;
        private Slider offsetSlider;
        private Slider bgmVolSlider;
        private Slider effectVolSlider;

        protected override void OnInit()
        {
            closeBtn = transform.Find("closeBtn").GetComponent<XButton>();
            offsetSlider = transform.Find("offsetSlider").GetComponent<Slider>();
            bgmVolSlider = transform.Find("bgmVolSlider").GetComponent<Slider>();
            effectVolSlider = transform.Find("effectVolSlider").GetComponent<Slider>();

            offsetSlider.value = UIManager.Instance.uiRoot.offset;
            bgmVolSlider.value = AudioManager.Instance.BGMVolume;
            effectVolSlider.value = AudioManager.Instance.EffectVolume;

            offsetSlider.onValueChanged.AddListener(value => UIManager.Instance.uiRoot.offset = value);
            bgmVolSlider.onValueChanged.AddListener(value => AudioManager.Instance.BGMVolume = value);
            effectVolSlider.onValueChanged.AddListener(value => AudioManager.Instance.EffectVolume = value);

            closeBtn.AddListener(CloseSelf);
        }
    }
}