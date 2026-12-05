using System;
using System.Net;
using System.Text;
using Examples.Lockstep;
using Framework.Core;
using Newtonsoft.Json;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class RoomLocalJoinItem : MonoBehaviour
    {
        public XTextMeshProUGUI idTxt;
        public XTextMeshProUGUI numTxt;
        public XTextMeshProUGUI ipPortTxt;
        public XButton joinBtn;

        private RoomLocalJoinUI.NetworkResponseData data;

        private IPAddress ip;
        private int port;
        
        [NonSerialized]
        public RoomLocalJoinUI ui;
        
        private void Awake()
        {
            joinBtn.AddListener(Join);
        }

        public void Init(in RoomLocalJoinUI.NetworkResponseData inData)
        {
            data = inData;

            var simpleData = inData.data.data;
            
            idTxt.text = simpleData.id.ToString();
            numTxt.text = StringUtility.Format("{0}/{1}", simpleData.playerNum, simpleData.maxPlayerNum);

            ip = data.endpoint.Address;
            port = simpleData.port;
            ipPortTxt.text = StringUtility.Format("{0}:{1}", ip, port);
        }

        private void Join()
        {
            ui.JoinRoom(ip, port);
        }
    }
}