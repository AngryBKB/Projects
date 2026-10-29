using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core.Game;
using Framework.Network;
using Framework.EntityComponent;
using Framework.Hash;
using Framework.Logger;

namespace Examples
{
    public class PlayersComponent : ComponentBase, IAwakeSystem
    {
        private readonly Dictionary<int, Player> players = new Dictionary<int, Player>();
        
        private int playerId;
        private const string AccountsFile = "accounts.txt";
        private readonly Dictionary<string, AccountData> accountDatas = new Dictionary<string, AccountData>();
        
        public void Awake()
        {
            LoadAccounts();
        }

        private async void LoadAccounts()
        {
            var datas = await FileHelper.ReadFiles<AccountData>(AccountsFile);
            GameThread.Post(() =>
            {
                if (datas != null)
                {
                    foreach (var data in datas)
                    {
                        accountDatas.Add(data.account, data);
                        if (data.playerData.id > playerId)
                        {
                            playerId = data.playerData.id;
                        }
                    }
                }

                var sceneNetworkComponent = entity.GetComponent<SceneNetworkComponent>();
                if (sceneNetworkComponent != null)
                {
                    sceneNetworkComponent.StartAccept();
                }
            });
        }
        
        public bool TryFindAccount(string account, out AccountData accountData)
        {
            return accountDatas.TryGetValue(account, out accountData);
        }

        public async Task<AccountData> TryFindOrCreateAccount(string account, string password)
        {
            if (accountDatas.TryGetValue(account, out var accountData))
            {
                if (accountData.password != password)
                {
                    return null;
                }
            }
            else
            {
                accountData = new AccountData();
                accountData.account = account;
                accountData.password = password;
                
                var playerData = new PlayerData();
                playerData.id = Interlocked.Add(ref playerId, 1);
                playerData.name = string.Format("name_{0}", playerData.id);

                accountData.playerData = playerData;

                accountDatas.Add(accountData.account, accountData);
            }

            accountData.token = EncryptionUtility.GenerateToken();
            accountData.tokenHash = MD5Utility.Value(accountData.token);
            await WriteFiles();
            return accountData;
        }
        
        public AccountData TryFindAccountByToken(string token)
        {
            var tokenHash = MD5Utility.Value(token);
            foreach (var accountData in accountDatas.Values)
            {
                if (accountData.tokenHash == tokenHash)
                {
                    return accountData;
                }
            }

            return null;
        }
        
        public void AddPlayer(Session session, PlayerData playerData)
        {
            var player = new Player(playerData);
            player.SetParent(session.GetEntityParent());
            
            player.session.SetSession((ISession)session);
            session.AddComponent<PlayerComponent>().player = player;
            
            players.Add(session.channelId, player);
            
            Log.DebugFormat("AddPlayer:{0}, {1}", session.channelId, player.userName);
        }

        public Player FindPlayer(int userId)
        {
            foreach (var player in players.Values)
            {
                if (player.userID == userId)
                {
                    return player;
                }
            }
            
            return null;
        }

        public async void PlayerRename(Player player, string newName)
        {
            player.playerData.name = newName;
            await WriteFiles();
        }
        
        public void RemovePlayer(Session session)
        {
            if (players.TryGetValue(session.channelId, out var player))
            {
                Log.DebugFormat("RemovePlayer:{0}, {1}", session.channelId, player.userName);
                
                players.Remove(session.channelId);
                var roomsComponent = session.GetEntityParent().GetComponent<RoomsComponent>();
                roomsComponent.OnPlayerLeaveRoom(player);
  
                Destroy(player);
            }
        }

        public void SendToAll(IMessage message)
        {
            foreach (var player in players.Values)
            {
                player.session.Send(message);
            }
        }

        public void CloseAll()
        {
            foreach (var player in players.Values)
            {
                player.session.Close();
            }
        }
        
        public void Foreach(Action<Player> action)
        {
            foreach (var player in players.Values)
            {
                action(player);
            }
        }

        private async Task WriteFiles()
        {
            await FileHelper.WriteFiles(AccountsFile, accountDatas.Values);
        }
    }
}