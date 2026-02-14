using System.Net;
using Framework.Core.Game;
using UnityEngine;

namespace Examples
{
    public class Player : PlayerBase
    {
        public static Player current;
        public ConnectionMode mode { get; private set; }

        public static void Setup()
        {
            current = new Player();
        }
        
        public void InitFromServer(PlayerData player)
        {
            userID = player.id;
            userName = player.name;
            exp = player.exp;
            mode = ConnectionMode.Online;

            session.onDisconnect += OnSessionDisconnect;
        }

        private void OnSessionDisconnect()
        {
            OnServerDisconnect(GameEntry.localization.Get("Tips_Disconnect"));
        }
        
        public void OnServerDisconnect(string tip)
        {
            Confirm.Show(tip, _ =>
            {
                LoginProcedure.ExitTo().Forget();
            }, false);
            
            session.onDisconnect -= OnSessionDisconnect;
        }

        public void InitLocalInfo()
        {
            userName = Dns.GetHostName() + Random.Range(1, 100);
            mode = ConnectionMode.Offline;
        }

        public void SetId(int newId)
        {
            userID = newId;
        }
    }

    public enum ConnectionMode
    {
        Online,
        Offline
    }
}