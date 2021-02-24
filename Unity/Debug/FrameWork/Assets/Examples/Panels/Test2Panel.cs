using System;
using Framework.Core;
using UnityEngine;

namespace Examples {
    public class Test2Panel : Panel {
        protected override void OnInit() {
            base.OnInit();
            XButton button = transform.Find("Button").GetComponent<XButton>();
            button.onClick.AddListener(() => {Log.Debug("on click");});
        }

        public override void AcceptMessage(Enum from, object arg) {
            Log.Debug(arg);
        }

        private void Update() {
            if (Input.GetKeyDown(KeyCode.C)) {
                UIManager.Instance.OpenUI(UIType.Test1);
            }
        }
    }
}
