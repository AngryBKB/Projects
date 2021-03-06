using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class Test2Panel : Panel
    {
        protected override void OnInit()
        {
            base.OnInit();
            XButton button = transform.Find("Button").GetComponent<XButton>();
            button.AddListener(() =>
            {
                Debug.Log("on click");
                SendMessage(UIType.Test1, "abc12!", UIType.Test2);
            });
        }
    }
}
