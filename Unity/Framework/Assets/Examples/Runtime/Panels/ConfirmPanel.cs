using Framework.Core;
using Framework.Extention;
using UnityEngine.UI;

namespace Examples
{
    public class ConfirmPanel : UI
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
        public static void Show(string content, Callback<XConfirmState> callback, bool showCancel = true)
        {
            var op = GameEntry.ui.OpenUI(UIType.Confirm);
            var confirmPanel = op.Cast<ConfirmPanel>();
            confirmPanel.Show(content, callback, showCancel);
        }
        
        public static XConfirmOperation ShowAsync(string content, bool showCancel = true)
        {
            var op = GameEntry.ui.OpenUI(UIType.Confirm);
            var confirmPanel = op.Cast<ConfirmPanel>();
            return confirmPanel.ShowAsync(content, showCancel);
        }
    }
}