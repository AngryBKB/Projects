using System;
using Examples.Lockstep;
using Framework.Core;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class RoomJoinItem : MonoBehaviour
    {
        public XTextMeshProUGUI idTxt;
        public XTextMeshProUGUI numTxt;
        public XButton joinBtn;

        private RoomSimpleData data;
        
        [NonSerialized]
        public RoomJoinUI ui;
        
        private void Awake()
        {
            joinBtn.AddListener(Join);
        }

        public void Init(in RoomSimpleData inData)
        {
            data = inData;
            idTxt.text = data.id.ToString();
            numTxt.text = StringUtility.Format("{0}/{1}", data.playerNum, data.maxPlayerNum);
        }

        private void Join()
        {
            ui.JoinRoom(data.id).Forget();
        }
    }
}