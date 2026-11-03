using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Examples.Lockstep;
using Examples.StateSync;
using Framework.Core.Game;
using Framework.Network;
using Framework.EntityComponent;
using Framework.Hash;
using Framework.Logger;

namespace Examples
{
    public class PlayersComponent : ComponentBase, IAwakeSystem, IUpdateSystem
    {
        private readonly Dictionary<int, Player> playersByChannel = new Dictionary<int, Player>();
        private readonly Dictionary<int, Player> playersById = new Dictionary<int, Player>();
        private readonly Dictionary<long, LoginSession> sessionsById = new Dictionary<long, LoginSession>();
        private readonly Dictionary<string, LoginSession> tokens = new Dictionary<string, LoginSession>();
        private readonly Dictionary<string, LoginSession> replayTokens = new Dictionary<string, LoginSession>();
        private readonly Dictionary<string, int> revokedTokens = new Dictionary<string, int>();
        private readonly HashSet<int> supersededChannels = new HashSet<int>();
        private readonly List<LoginSession> retained = new List<LoginSession>();
        private readonly List<LoginSession> expired = new List<LoginSession>();

        private int playerId;
        private long loginSessionId;
        private const string AccountsFile = "accounts.txt";
        private readonly Dictionary<string, AccountData> accountDatas = new Dictionary<string, AccountData>();

        public void Awake()
        {
            LoadAccounts();
        }

        public void Update()
        {
            if (retained.Count == 0)
            {
                return;
            }

            var now = Time.time;
            expired.Clear();
            for (var i = 0; i < retained.Count; i++)
            {
                var login = retained[i];
                if (login.state == LoginSessionState.Disconnected && now >= login.expireAt)
                {
                    expired.Add(login);
                }
            }

            for (var i = 0; i < expired.Count; i++)
            {
                Expire(expired[i]);
            }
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

        public string AddPlayer(Session session, string account, PlayerData playerData)
        {
            var player = new Player(playerData);
            player.SetParent(session.GetEntityParent());
            player.keepRuntimeOnDisconnect = true;

            var login = new LoginSession();
            login.id = ++loginSessionId;
            login.account = account;
            login.playerId = player.userID;
            login.generation = 1;
            login.createdAt = Time.time;
            login.lastActivityAt = login.createdAt;
            login.state = LoginSessionState.Connected;
            login.player = player;
            var reconnectToken = ReconnectToken.Create();
            login.tokenHash = ReconnectToken.Hash(reconnectToken);

            player.loginSession = login;
            sessionsById.Add(login.id, login);
            tokens.Add(login.tokenHash, login);
            playersById.Add(player.userID, player);
            Bind(login, session);

            Log.DebugFormat("AddPlayer session:{0} player:{1} channel:{2} generation:{3}", login.id, player.userID, session.channelId, login.generation);
            return reconnectToken;
        }

        public int TryReconnect(Session session, string token, out LoginSession login, out string nextToken)
        {
            login = null;
            nextToken = null;
            var hash = ReconnectToken.Hash(token);
            if (string.IsNullOrEmpty(hash))
            {
                return NetError.ERR_Reconnect_TokenInvalid;
            }

            if (revokedTokens.TryGetValue(hash, out var revoked))
            {
                Log.DebugFormat("reconnect revoked channel:{0} error:{1}", session.channelId, revoked);
                return revoked;
            }

            if (replayTokens.ContainsKey(hash))
            {
                Log.DebugFormat("reconnect replay channel:{0}", session.channelId);
                return NetError.ERR_Reconnect_TokenReplayed;
            }

            if (!tokens.TryGetValue(hash, out login))
            {
                Log.DebugFormat("reconnect invalid channel:{0}", session.channelId);
                return NetError.ERR_Reconnect_TokenInvalid;
            }

            var error = login.TryRotate(token, Time.time, out nextToken);
            if (error != 0)
            {
                if (login.state == LoginSessionState.Expired)
                {
                    Revoke(login, NetError.ERR_Reconnect_SessionExpired);
                    retained.Remove(login);
                    DestroyPlayer(login.player, false);
                }

                Log.DebugFormat("reconnect rejected session:{0} player:{1} error:{2}", login.id, login.playerId, error);
                login = null;
                nextToken = null;
                return error;
            }

            RememberReplay(login);
            tokens[login.tokenHash] = login;
            Resume(login, session);
            Log.DebugFormat("reconnect ok session:{0} player:{1} channel:{2} generation:{3}", login.id, login.playerId, session.channelId, login.generation);
            return 0;
        }

        public bool AllowMessage(Session session)
        {
            if (supersededChannels.Contains(session.channelId))
            {
                return false;
            }

            var guard = session.GetComponent<ConnectionGuard>();
            if (guard == null)
            {
                return true;
            }

            if (!sessionsById.TryGetValue(guard.loginSessionId, out var login))
            {
                return false;
            }

            return LoginSession.IsCurrentConnection(login.state, login.generation, login.channelId, guard.generation, session.channelId);
        }

        public void Touch(Player player)
        {
            if (player != null && player.loginSession != null && player.loginSession.state == LoginSessionState.Connected)
            {
                player.loginSession.lastActivityAt = Time.time;
            }
        }

        public Player FindPlayer(int userId)
        {
            playersById.TryGetValue(userId, out var player);
            return player;
        }

        public async void PlayerRename(Player player, string newName)
        {
            player.playerData.name = newName;
            await WriteFiles();
        }

        public void OnConnectionLost(Session session)
        {
            if (session == null)
            {
                return;
            }

            if (supersededChannels.Remove(session.channelId))
            {
                Log.DebugFormat("ignore superseded channel:{0}", session.channelId);
                return;
            }

            if (!playersByChannel.TryGetValue(session.channelId, out var player))
            {
                return;
            }

            var login = player.loginSession;
            if (login == null || login.state == LoginSessionState.Kicked || login.state == LoginSessionState.Closed || login.state == LoginSessionState.Expired)
            {
                DestroyPlayer(player, true);
                return;
            }

            Retain(player, login, session.channelId);
        }

        public void RemovePlayer(Session session)
        {
            OnConnectionLost(session);
        }

        public void SendToAll(IMessage message)
        {
            foreach (var player in playersById.Values)
            {
                player.session.Send(message);
            }
        }

        public void CloseAll()
        {
            var players = new List<Player>(playersById.Values);
            for (var i = 0; i < players.Count; i++)
            {
                ForceClose(players[i], LoginSessionState.Closed, false);
            }
        }

        public void Foreach(Action<Player> action)
        {
            foreach (var player in playersById.Values)
            {
                action(player);
            }
        }

        public void ReplaceWithNewLogin(Player player)
        {
            ForceClose(player, LoginSessionState.Kicked, true);
        }

        private void Bind(LoginSession login, Session session)
        {
            login.channelId = session.channelId;
            login.state = LoginSessionState.Connected;
            login.player.session.SetSession((ISession)session);

            var guard = session.GetComponent<ConnectionGuard>();
            if (guard == null)
            {
                guard = session.AddComponent<ConnectionGuard>();
            }

            guard.loginSessionId = login.id;
            guard.generation = login.generation;

            var playerComponent = session.GetComponent<PlayerComponent>();
            if (playerComponent == null)
            {
                playerComponent = session.AddComponent<PlayerComponent>();
            }

            playerComponent.player = login.player;
            playersByChannel[session.channelId] = login.player;
            login.player.GetComponent<PingComponent>().SetWatching(true);
        }

        private void Resume(LoginSession login, Session session)
        {
            var oldChannel = login.channelId;
            if (oldChannel != 0 && oldChannel != session.channelId)
            {
                supersededChannels.Add(oldChannel);
                playersByChannel.Remove(oldChannel);
                var oldSession = login.player.session.session as Session;
                if (oldSession != null && oldSession.channelId == oldChannel && oldSession.isConnect)
                {
                    oldSession.Close();
                }
            }

            retained.Remove(login);
            login.disconnectedAt = 0d;
            login.expireAt = 0d;
            login.generation += 1;
            login.player.keepRuntimeOnDisconnect = true;
            Bind(login, session);
        }

        private void Retain(Player player, LoginSession login, int channelId)
        {
            playersByChannel.Remove(channelId);
            login.channelId = 0;
            login.state = LoginSessionState.Disconnected;
            login.disconnectedAt = Time.time;
            login.expireAt = login.disconnectedAt + RetainSeconds(player);
            login.lastActivityAt = login.disconnectedAt;
            if (!retained.Contains(login))
            {
                retained.Add(login);
            }

            player.GetComponent<PingComponent>().SetWatching(false);
            Log.DebugFormat("retain session:{0} player:{1} channel:{2} expire:{3}", login.id, player.userID, channelId, login.expireAt);
        }

        private float RetainSeconds(Player player)
        {
            var rooms = entity.GetComponent<RoomsComponent>();
            var room = rooms != null ? rooms.FindRoomByPlayerId(player.userID) : null;
            if (room != null)
            {
                if (room.isInGame)
                {
                    return SessionRetainConfig.LockstepPlayingSeconds;
                }

                return SessionRetainConfig.LockstepWaitingSeconds;
            }

            var lobby = entity.GetChild<Lobby>();
            if (lobby != null && lobby.FindUnit(player.userID) != null)
            {
                return SessionRetainConfig.LobbySeconds;
            }

            return SessionRetainConfig.IdleSeconds;
        }

        private void Expire(LoginSession login)
        {
            login.state = LoginSessionState.Expired;
            retained.Remove(login);
            Log.DebugFormat("expire session:{0} player:{1}", login.id, login.playerId);
            Revoke(login, NetError.ERR_Reconnect_SessionExpired);
            DestroyPlayer(login.player, true);
        }

        private void ForceClose(Player player, LoginSessionState reason, bool notifyKick)
        {
            if (player == null)
            {
                return;
            }

            player.keepRuntimeOnDisconnect = false;
            var login = player.loginSession;
            if (login != null)
            {
                login.state = reason;
            }

            var netSession = player.session.session as Session;
            if (netSession != null)
            {
                supersededChannels.Add(netSession.channelId);
                if (notifyKick && netSession.isConnect)
                {
                    netSession.Send(new S_Kicked());
                }

                if (netSession.isConnect)
                {
                    netSession.Close();
                }
            }

            var error = reason == LoginSessionState.Kicked ? NetError.ERR_Reconnect_Kicked : NetError.ERR_Reconnect_SessionExpired;
            if (login != null)
            {
                Revoke(login, error);
                retained.Remove(login);
            }

            DestroyPlayer(player, true);
        }

        private void DestroyPlayer(Player player, bool leaveRuntime)
        {
            if (player == null || !playersById.ContainsKey(player.userID))
            {
                return;
            }

            Log.DebugFormat("DestroyPlayer:{0}", player.userID);
            playersById.Remove(player.userID);
            if (player.loginSession != null)
            {
                playersByChannel.Remove(player.loginSession.channelId);
                player.loginSession.player = null;
                player.loginSession = null;
            }

            if (leaveRuntime)
            {
                var rooms = entity.GetComponent<RoomsComponent>();
                if (rooms != null)
                {
                    rooms.OnPlayerLeaveRoom(player, true);
                }

                var lobby = entity.GetChild<Lobby>();
                if (lobby != null)
                {
                    lobby.Leave(player);
                }
            }

            Destroy(player);
        }

        private void RememberReplay(LoginSession login)
        {
            if (!string.IsNullOrEmpty(login.previousHash))
            {
                replayTokens[login.previousHash] = login;
            }

            tokens.Remove(login.previousHash);
        }

        private void Revoke(LoginSession login, int error)
        {
            if (login == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(login.tokenHash))
            {
                tokens.Remove(login.tokenHash);
                if (revokedTokens.Count > 1024)
                {
                    revokedTokens.Clear();
                }

                revokedTokens[login.tokenHash] = error;
            }

            var replayed = new List<string>();
            foreach (var pair in replayTokens)
            {
                if (pair.Value == login)
                {
                    replayed.Add(pair.Key);
                }
            }

            for (var i = 0; i < replayed.Count; i++)
            {
                replayTokens.Remove(replayed[i]);
            }

            sessionsById.Remove(login.id);
        }

        private async Task WriteFiles()
        {
            await FileHelper.WriteFiles(AccountsFile, accountDatas.Values);
        }
    }
}
