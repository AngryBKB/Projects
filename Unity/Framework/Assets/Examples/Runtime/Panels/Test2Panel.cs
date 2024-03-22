using Framework.Core;
using Framework.Core.Extention;
using Framework.Logger;

namespace Examples
{
    public class Test2Panel : UI
    {
        protected override void OnInit()
        {
            base.OnInit();
            var button = transform.Find("Button").GetComponent<XButton>();
            button.AddListener(() =>
            {
                Log.Debug("on click");
                this.SendMessage(UIType.Main, "abc12!");
            });
        }
    }
}
