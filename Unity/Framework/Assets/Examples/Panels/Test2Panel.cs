using Framework.Core;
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
                SendMessage((int)UIType.Main, "abc12!", (int)UIType.Test2);
            });
        }
    }
}
