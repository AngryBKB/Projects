using Framework.Core;
using UnityEngine.UI;

namespace Examples
{
    public class SettingPanel : UI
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

            //offsetSlider.value = GameEntry.ui.offset;
            bgmVolSlider.value = GameEntry.sound.GetVolume(1);
            effectVolSlider.value = GameEntry.sound.GetVolume(2);

            offsetSlider.onValueChanged.AddListener(value =>
            {
                //GameEntry.ui.offset = value;
                GameEntry.settings.SetFloat(SettingsKey.ScreenHorizontalOffset, value);
            });
            
            bgmVolSlider.onValueChanged.AddListener(value =>
            {
                GameEntry.sound.SetVolume(1, value);
                GameEntry.settings.SetFloat(string.Format(SettingsKey.SoundVolume, 1), value);
            });
            
            effectVolSlider.onValueChanged.AddListener(value =>
            {
                GameEntry.sound.SetVolume(2, value);
                GameEntry.settings.SetFloat(string.Format(SettingsKey.SoundVolume, 2), value);
            });

            closeBtn.AddListener(CloseSelf);
        }
    }
}