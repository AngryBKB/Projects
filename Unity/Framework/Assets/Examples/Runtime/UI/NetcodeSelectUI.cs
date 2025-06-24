using Framework.Core;
using Framework.Core.Game;
using UnityEngine.UI;

namespace Examples
{
    public class NetcodeSelectUI : UIBase
    {
        public void OpenBasic()
        {
            Open("Scenes/Netcode/Basic/Scene.unity");
        }

        public void OpenPong()
        {
            Open("Scenes/Netcode/Pong/Scene.unity");
        }

        private static void Open(string scene)
        {
            var procedure = new NetcodeProcedure();
            GameEntry.procedure.SaveData(procedure, new NetcodeProcedureData() { scene = scene });
            GameEntry.procedure.Change<NetcodeProcedure>();
        }
        
        protected override void OnInit()
        {
            var btn = transform.Find("Close").GetComponent<Button>();
            btn.AddListener(CloseUI);
        }
    }
}