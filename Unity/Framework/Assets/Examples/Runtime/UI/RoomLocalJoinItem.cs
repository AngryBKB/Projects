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
        public XText idTxt;
        public XText numTxt;
        public XText ipPortTxt;
        public XButton joinBtn;

        private NetworkResponseData data;

        private IPAddress ip;
        private int port;
        
        [NonSerialized]
        public RoomLocalJoinUI ui;
        
        private void Awake()
        {
            joinBtn.AddListener(Join);
        }

        public void Init(NetworkResponseData inData)
        {
            data = inData;
            
            var json = Encoding.UTF8.GetString(inData.bytes);
            var simpleData = JsonConvert.DeserializeObject<RoomLocalSimpleData>(json);
            
            idTxt.text = simpleData.id.ToString();
            numTxt.text = StringUtility.Format("{0}/{1}", simpleData.playerNum, simpleData.maxPlayerNum);

            ip = inData.ip;
            port = simpleData.port;
            ipPortTxt.text = StringUtility.Format("{0}:{1}", ip, port);
        }

        private void Join()
        {
            ui.JoinRoom(ip, port);
        }
    }
}