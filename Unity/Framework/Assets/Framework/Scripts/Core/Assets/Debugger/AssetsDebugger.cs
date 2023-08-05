#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.Networking.PlayerConnection;

namespace Framework.Core
{
    public class AssetsDebugger : MonoBehaviour
    {
        private void OnEnable()
        {
#if DEVELOPMENT_BUILD
            PlayerConnection.instance.Register(AssetsDebuggerDefine.MsgSendEditorToPlayer, OnHandleEditorMessage);
#endif
        }

        private void OnHandleEditorMessage(MessageEventArgs arg)
        {
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                var data = GameEntry.assets.CreateAssetsDebuggerData();
            }
        }

        private void OnDisable()
        {
#if DEVELOPMENT_BUILD
            PlayerConnection.instance.Unregister(AssetsDebuggerDefine.MsgSendEditorToPlayer, OnHandleEditorMessage);
#endif
        }
    }
}

#endif