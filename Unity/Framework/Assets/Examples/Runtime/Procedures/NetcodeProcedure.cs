using System.Collections;
using Framework.Core;
using Framework.Core.Game;
using Framework.Core.Extention;
using Framework.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Examples
{
    public class NetcodeProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();
            
            var data = (NetcodeProcedureData)GameEntry.procedure.GetData(this);
            sceneAsset = Assets.current.LoadScene(data.scene) as SceneAsset;
            yield return sceneAsset;
            
            yield return GameEntry.ui.OpenUI(UIType.NightForest);
            yield return FadeOut();
        }
        
        protected override void OnEscape(params object[] args)
        {
        }
        
        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameEntry.ui.CloseAllUI(true);
            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.Shutdown();
            }
            
            yield return sceneAsset.UnloadAsync();
            yield return base.Leave();
        }
    }

    public class NetcodeProcedureData : ProcedureData
    {
        public string scene;
    }
}