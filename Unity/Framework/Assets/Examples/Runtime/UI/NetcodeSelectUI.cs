using Framework.Core;
using Framework.Core.Game;
using UnityEngine.UI;

namespace Examples
{
    public class NetcodeSelectUI : UIBase
    {
        protected override void OnInit()
        {
            var btn = transform.Find("Close").GetComponent<Button>();
            btn.AddListener(CloseUI);
        }
        
        public void OpenBasic()
        {
            Open("Scenes/Netcode/Basic/Scene.unity");
        }

        public void OpenPong()
        {
            Open("Scenes/Netcode/Pong/Scene.unity");
        }

        public void OpenCounter()
        {
            Open("Scenes/Netcode/Counter/Scene.unity");
        }

        public void OpenStarForce()
        {
            Open("Scenes/Netcode/StarForce/Scene.unity");
        }

        private static void Open(string scene)
        {
            GameContext.procedure.SaveData<NetcodeProcedure>(new NetcodeProcedureData() { scene = scene });
            GameContext.procedure.Change<NetcodeProcedure>();
        }
    }
}