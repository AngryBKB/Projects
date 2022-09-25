using Framework.Core;
using UnityEngine.UI;

namespace Examples
{
    public class SettingPanel : UI
    {
        private XButton closeBtn;
        private Slider offsetSlider;
        private XButton offsetResetBtn;
        private Slider musicVolSlider;
        private XButton musicResetBtn;
        private Slider effectVolSlider;
        private XButton effectResetBtn;

        protected override void OnInit()
        {
            closeBtn = transform.Find("closeBtn").GetComponent<XButton>();
            offsetSlider = transform.Find("grid/offset/slider").GetComponent<Slider>();
            offsetResetBtn = transform.Find("grid/offset/resetBtn").GetComponent<XButton>();
            musicVolSlider = transform.Find("grid/music/slider").GetComponent<Slider>();
            musicResetBtn = transform.Find("grid/music/resetBtn").GetComponent<XButton>();
            effectVolSlider = transform.Find("grid/effect/slider").GetComponent<Slider>();
            effectResetBtn = transform.Find("grid/effect/resetBtn").GetComponent<XButton>();
            
            offsetSlider.value = GameEntry.ui.offset.x;
            musicVolSlider.value = GameEntry.sound.GetVolume(1);
            effectVolSlider.value = GameEntry.sound.GetVolume(2);

            offsetSlider.onValueChanged.AddListener(value =>
            {
                var offset = GameEntry.ui.offset;
                offset.x = offset.y = value;
                GameEntry.ui.offset = offset;
                GameEntry.settings.SetFloat(SettingsKey.ScreenHorizontalOffset, value);
            });
            
            offsetResetBtn.AddListener(() =>
            {
                offsetSlider.value = UIRoot.GetDefaultOffset().x;
            });
            
            musicVolSlider.onValueChanged.AddListener(value =>
            {
                GameEntry.sound.SetVolume(1, value);
                GameEntry.settings.SetFloat(string.Format(SettingsKey.SoundVolume, 1), value);
            });
            
            musicResetBtn.AddListener(() =>
            {
                musicVolSlider.value = GameEntry.sound.GetDefaultVolume(1);;
            });
            
            effectVolSlider.onValueChanged.AddListener(value =>
            {
                GameEntry.sound.SetVolume(2, value);
                GameEntry.settings.SetFloat(string.Format(SettingsKey.SoundVolume, 2), value);
            });
            
            effectResetBtn.AddListener(() =>
            {
                effectVolSlider.value = GameEntry.sound.GetDefaultVolume(2);;
            });

            closeBtn.AddListener(CloseSelf);
        }
    }
}