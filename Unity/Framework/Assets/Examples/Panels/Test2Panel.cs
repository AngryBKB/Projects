using Framework.Core;
using Framework.Extention;
using UnityEngine;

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
                Debug.Log("on click");
                this.SendMessage(UIType.Main, "abc12!");
            });
        }
    }
}
