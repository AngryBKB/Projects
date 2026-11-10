using Framework.Core;
using Framework.Core.Extension;
using Framework.Core.Game;

namespace Examples
{
    public class ConfirmUI : UIBase
    {
        private XConfirmAsync confirmAsync;

        protected override void OnInit()
        {
            base.OnInit();
            confirmAsync = transform.Find("Content").GetComponent<XConfirmAsync>();
            confirmAsync.Hide();
        }

        public void Show(string content)
        {
            confirmAsync.Show(content, null, false);
        }

        public void Show(string content, Callback<XConfirmState> callback, bool showCancel)
        {
            confirmAsync.Show(content, callback, showCancel);
        }
        
        public XConfirmOperation ShowAsync(string content, bool showCancel)
        {
            return confirmAsync.ShowAsync(content, showCancel);
        }
    }

    public static class Confirm
    {
        public static void Show(string content, Callback<XConfirmState> callback = null, bool showCancel = true)
        {
            if (GameContext.ui.GetUI(UIType.Confirm, out var ui))
            {
                var confirmPanel = (ConfirmUI)ui;
                confirmPanel.Show(content, callback, showCancel);
            }
        }
        
        public static XConfirmOperation ShowAsync(string content, bool showCancel = true)
        {
            if (GameContext.ui.GetUI(UIType.Confirm, out var ui))
            {
                var confirmPanel = (ConfirmUI)ui;
                return confirmPanel.ShowAsync(content, showCancel);
            }

            return null;
        }
    }
}