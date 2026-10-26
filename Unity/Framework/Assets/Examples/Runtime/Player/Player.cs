using System.Net;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Game;
using Framework.EntityComponent;
using UnityEngine;

namespace Examples
{
    public class Player : PlayerBase
    {
        public static Player current;
        public ConnectionMode mode { get; private set; }

        public override int level
        {
            get
            {
                return exp / 100 + 1;
            }
        }

        public static void Setup()
        {
            current = new Player();
            current.AddComponent<PlayerComponent>();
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
            session.onDisconnect -= OnSessionDisconnect;

            if (!GameApplication.isAlive)
            {
                return;
            }
            
            Confirm.Show(tip, _ =>
            {
                LoginProcedure.ExitTo();
            }, false);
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

        public void OnDestroy()
        {
            session.onDisconnect -= OnSessionDisconnect;
            if (mode == ConnectionMode.Online)
            {
                GameDatabaseContainer.Instance.OnExitGame(); 
                session.Close();
            }
            else
            {
                RoomManager.Instance.Dispose();
            }
        }
    }

    public class PlayerComponent : ComponentBase, IDestroySystem
    {
        public void OnDestroy()
        {
            var player = (Player)entity;
            if (player != null)
            {
                player.OnDestroy();
            }
        }
    }

    public enum ConnectionMode
    {
        Online,
        Offline
    }
}