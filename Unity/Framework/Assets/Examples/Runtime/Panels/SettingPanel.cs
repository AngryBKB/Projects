using Framework.Core;
using UnityEngine.UI;

namespace Examples
{
    public class SettingPanel : UIBase
    {
        private XButton closeBtn;
        private Slider offsetSlider;
        private XButton offsetResetBtn;
        private Slider musicVolSlider;
        private XButton musicResetBtn;
        private Slider effectVolSlider;
        private XButton effectResetBtn;

        #region Language

        private Toggle chineseToogle;
        private Toggle englishToogle;
        private Toggle japaneseToogle;

        #endregion

        protected override void OnInit()
        {
            closeBtn = transform.Find("closeBtn").GetComponent<XButton>();
            offsetSlider = transform.Find("grid/offset/slider").GetComponent<Slider>();
            offsetResetBtn = transform.Find("grid/offset/resetBtn").GetComponent<XButton>();
            musicVolSlider = transform.Find("grid/music/slider").GetComponent<Slider>();
            musicResetBtn = transform.Find("grid/music/resetBtn").GetComponent<XButton>();
            effectVolSlider = transform.Find("grid/effect/slider").GetComponent<Slider>();
            effectResetBtn = transform.Find("grid/effect/resetBtn").GetComponent<XButton>();
            chineseToogle = transform.Find("grid/language/chinese").GetComponent<Toggle>();
            englishToogle = transform.Find("grid/language/english").GetComponent<Toggle>();
            japaneseToogle = transform.Find("grid/language/japanese").GetComponent<Toggle>();
            
            offsetSlider.value = GameEntry.ui.offset.x;
            musicVolSlider.value = GameEntry.sound.GetVolume(1);
            effectVolSlider.value = GameEntry.sound.GetVolume(2);

            offsetSlider.onValueChanged.AddListener(value =>
            {
                var offset = GameEntry.ui.offset;
                offset.x = offset.y = value;
                GameEntry.ui.offset = offset;
                GameEntry.settings.SetFloat(Settings.Key.ScreenHorizontalOffset, value);
            });
            
            offsetResetBtn.AddListener(() =>
            {
                offsetSlider.value = UIRoot.GetDefaultOffset().x;
            });
            
            musicVolSlider.onValueChanged.AddListener(value =>
            {
                GameEntry.sound.SetVolume(1, value);
                GameEntry.settings.SetFloat(string.Format(Settings.Key.SoundVolume, 1), value);
            });
            
            musicResetBtn.AddListener(() =>
            {
                musicVolSlider.value = GameEntry.sound.GetDefaultVolume(1);;
            });
            
            effectVolSlider.onValueChanged.AddListener(value =>
            {
                GameEntry.sound.SetVolume(2, value);
                GameEntry.settings.SetFloat(string.Format(Settings.Key.SoundVolume, 2), value);
            });
            
            effectResetBtn.AddListener(() =>
            {
                effectVolSlider.value = GameEntry.sound.GetDefaultVolume(2);;
            });

            switch (GameEntry.localization.GetLanguage())
            {
                case Language.ChineseSimplified:
                    chineseToogle.isOn = true;
                    break;
                case Language.English:
                    englishToogle.isOn = true;
                    break;
                case Language.Japanese:
                    japaneseToogle.isOn = true;
                    break;
            }
            
            chineseToogle.onValueChanged.AddListener(isOn =>
            {
                if (isOn)
                {
                    GameEntry.localization.SetLanguage(Language.ChineseSimplified);
                }
            });
            
            englishToogle.onValueChanged.AddListener(isOn =>
            {
                if (isOn)
                {
                    GameEntry.localization.SetLanguage(Language.English);
                }
            });
            
            japaneseToogle.onValueChanged.AddListener(isOn =>
            {
                if (isOn)
                {
                    GameEntry.localization.SetLanguage(Language.Japanese);
                }
            });

            closeBtn.AddListener(CloseUI);
        }
    }
}