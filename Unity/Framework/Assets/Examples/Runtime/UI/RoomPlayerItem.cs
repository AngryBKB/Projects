using Examples.Lockstep;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class RoomPlayerItem : MonoBehaviour
    {
        public XText nameTxt;
        
        public void Init(RoomPlayerData data)
        {
            nameTxt.text = data.name;
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}