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

            offsetSlider.value = GameEntry.ui.uiRoot.offset;
            bgmVolSlider.value = GameEntry.sound.BGMVolume;
            effectVolSlider.value = GameEntry.sound.EffectVolume;

            offsetSlider.onValueChanged.AddListener(value => GameEntry.ui.uiRoot.offset = value);
            bgmVolSlider.onValueChanged.AddListener(value => GameEntry.sound.BGMVolume = value);
            effectVolSlider.onValueChanged.AddListener(value => GameEntry.sound.EffectVolume = value);

            closeBtn.AddListener(CloseSelf);
        }
    }
}