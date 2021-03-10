using Framework.Core;
using UnityEngine.UI;

namespace Examples
{
    public class LoginPanel : Panel
    {
        private Button enterBtn;

        protected override void OnInit()
        {
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();
            enterBtn.AddListener(StartGame);
        }

        private void StartGame()
        {
            CloseSelf();
            UIManager.Instance.OpenUI(UIType.Test1);
        }
    }
}