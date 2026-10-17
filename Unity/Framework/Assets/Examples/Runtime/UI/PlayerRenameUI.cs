using Framework.Core;
using Framework.Core.Game;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine.UI;

namespace Examples
{
    public class PlayerRenameUI : UIBase
    {
        public TMP_InputField inputField;
        public Button sureBtn;
        public Button closeBtn;

        protected override void OnInit()
        {
            base.OnInit();
            sureBtn.AddListener(SureBtn);
            closeBtn.AddListener(CloseUI);
        }

        private void SureBtn()
        {
            SureBtnAsync().ForgetWithLog(nameof(SureBtn));
        }

        private async UniTask SureBtnAsync()
        {
            var text = inputField.text;
            if (string.IsNullOrEmpty(text))
            {
                FloatingTextUI.ShowFloatingTextByKey("Common_Input_Empty");
                return;
            }

            if (text == Player.current.name)
            {
                FloatingTextUI.ShowFloatingTextByKey("Player_Rename_Input_Same");
                return;
            }

            var c2s_rename = new C2S_Rename();
            c2s_rename.name = text;
            var s2c_response = await Player.current.session.Call(c2s_rename) as S2C_Response;
            if (s2c_response.IsSuccess())
            {
                FloatingTextUI.ShowFloatingTextByKey("Player_Rename_Success");
                CloseUI();
            }
        }
    }
}
