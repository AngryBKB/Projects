using Framework.Core;
using Framework.Core.Extention;
using Framework.Logger;
using Framework.Core.Game;

namespace Examples
{
    public class Test2UI : UIBase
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
