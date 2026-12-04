#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.InputSystem;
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
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                var data = Assets.current.CreateAssetsDebuggerData();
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