using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine.UI;
using Framework.Core.Game;
using UnityEngine;

namespace Examples
{
    public class SettingUI : UIBase
    {
        private XButton closeBtn;
        private Slider offsetSlider;
        private XButton offsetResetBtn;
        private Slider musicVolSlider;
        private XButton musicResetBtn;
        private Slider effectVolSlider;
        private XButton effectResetBtn;
        private XText resolutionTxt;

        #region Language

        private Toggle chineseToggle;
        private Toggle englishToggle;
        private Toggle japaneseToggle;

        #endregion

        private int resolutionIndex;

        protected override void OnInit()
        {
            closeBtn = transform.Find("closeBtn").GetComponent<XButton>();
            offsetSlider = transform.Find("grid/offset/slider").GetComponent<Slider>();
            offsetResetBtn = transform.Find("grid/offset/resetBtn").GetComponent<XButton>();
            musicVolSlider = transform.Find("grid/music/slider").GetComponent<Slider>();
            musicResetBtn = transform.Find("grid/music/resetBtn").GetComponent<XButton>();
            effectVolSlider = transform.Find("grid/effect/slider").GetComponent<Slider>();
            effectResetBtn = transform.Find("grid/effect/resetBtn").GetComponent<XButton>();
            chineseToggle = transform.Find("grid/language/chinese").GetComponent<Toggle>();
            englishToggle = transform.Find("grid/language/english").GetComponent<Toggle>();
            japaneseToggle = transform.Find("grid/language/japanese").GetComponent<Toggle>();

            offsetSlider.value = GameEntry.ui.offset.x;
            musicVolSlider.value = GameEntry.sound.GetVolume(1);
            effectVolSlider.value = GameEntry.sound.GetVolume(2);

            offsetSlider.onValueChanged.AddListener(value =>
            {
                var offset = GameEntry.ui.offset;
                offset.x = offset.y = value;
                GameEntry.ui.offset = offset;
                GameEntry.settings.SetFloat(Keys.ScreenHorizontalOffset, value);
            });
            
            offsetResetBtn.AddListener(() =>
            {
                offsetSlider.value = UIRoot.GetDefaultOffset().x;
            });
            
            musicVolSlider.onValueChanged.AddListener(value =>
            {
                GameEntry.sound.SetVolume((int)SoundGroupType.Music, value);
                GameEntry.settings.SetFloat(string.Format(Keys.SoundVolume, SoundGroupType.Music), value);
            });
            
            musicResetBtn.AddListener(() =>
            {
                musicVolSlider.value = GameEntry.sound.GetDefaultVolume((int)SoundGroupType.Music);;
            });
            
            effectVolSlider.onValueChanged.AddListener(value =>
            {
                GameEntry.sound.SetVolume((int)SoundGroupType.Effect, value);
                GameEntry.settings.SetFloat(string.Format(Keys.SoundVolume, SoundGroupType.Effect), value);
            });
            
            effectResetBtn.AddListener(() =>
            {
                effectVolSlider.value = GameEntry.sound.GetDefaultVolume((int)SoundGroupType.Effect);;
            });

            switch (GameEntry.localization.GetLanguage())
            {
                case Language.ChineseSimplified:
                    chineseToggle.isOn = true;
                    break;
                case Language.English:
                    englishToggle.isOn = true;
                    break;
                case Language.Japanese:
                    japaneseToggle.isOn = true;
                    break;
            }
            
            chineseToggle.onValueChanged.AddListener(isOn =>
            {
                if (isOn)
                {
                    GameEntry.localization.SetLanguage(Language.ChineseSimplified);
                }
            });
            
            englishToggle.onValueChanged.AddListener(isOn =>
            {
                if (isOn)
                {
                    GameEntry.localization.SetLanguage(Language.English);
                }
            });
            
            japaneseToggle.onValueChanged.AddListener(isOn =>
            {
                if (isOn)
                {
                    GameEntry.localization.SetLanguage(Language.Japanese);
                }
            });
            
            var resolutionTran = transform.Find("grid/resolution");
            var resolutionGo = resolutionTran.gameObject;
            resolutionTxt = resolutionTran.Find("bg/resolutionTxt").GetComponent<XText>();

#if !UNITY_EDITOR
            if (PlatformService.platform == Platform.Windows)
#endif
            {
                resolutionGo.SetActive(true);
                var btn = resolutionTran.Find("btnPre").GetComponent<XButton>();
                btn.AddListener(() =>
                {
                    if (SetResolutionTxt(resolutionIndex - 1))
                    {
                        GameEntry.settings.SetInt(Keys.Resolution_Index, resolutionIndex);

                        var resolution = Settings.GetResolutionByIndex(resolutionIndex);
                        SystemHelper.SetScreenResolution((int)resolution.x, (int)resolution.y);
                    }
                });

                btn = resolutionTran.Find("btnNext").GetComponent<XButton>();
                btn.AddListener(() =>
                {
                    if (SetResolutionTxt(resolutionIndex + 1))
                    {
                        GameEntry.settings.SetInt(Keys.Resolution_Index, resolutionIndex);
                        
                        var resolution = Settings.GetResolutionByIndex(resolutionIndex);
                        SystemHelper.SetScreenResolution((int)resolution.x, (int)resolution.y);
                    }
                });
            }
#if !UNITY_EDITOR
            else
            {
                resolutionGo.SetActive(false);
            }
#endif

            var index = GameEntry.settings.GetInt(Keys.Resolution_Index);
            SetResolutionTxt(index);

            closeBtn.AddListener(CloseUI);
        }

        private bool SetResolutionTxt(int index)
        {
            if (index < 0)
            {
                return false;
            }
            
            var resolutions = Settings.GetResolutions();
            if (index >= resolutions.Count)
            {
                return false;
            }

            resolutionIndex = index;
            var resolution = resolutions[resolutionIndex];
            resolutionTxt.text = StringUtility.Format("{0}x{1}", resolution.x, resolution.y);
            return true;
        }
    }
    
    public class SettingsUIOperation : ExampleUIOperation
    {
        private CanvasGroup canvasGroup;
        public SettingsUIOperation(UIConfig config) : base(config)
        {
        }

        protected override void Instantiate()
        {
            base.Instantiate();
            if (ui != null)
            {
                canvasGroup = ui.gameObject.RequireComponent<CanvasGroup>();
                canvasGroup.alpha = 0;
            }
        }

        protected override async void Complete()
        {
            base.Complete();

            await UniTask.DelayFrame(1);
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1;
            }
        }

        [CustomUIOperation(id = (int)UIType.Setting)]
        public static UIOperation CustomUIOperation(UIConfig config)
        {
            return new SettingsUIOperation(config);
        }
    }
}