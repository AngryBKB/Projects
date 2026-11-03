using System;
using System.Security.Cryptography;
using System.Text;
using Framework.Hash;
using Framework.Network;

namespace Examples
{
    public enum LoginSessionState
    {
        Connected,
        Disconnected,
        Reconnecting,
        Expired,
        Kicked,
        Closed
    }

    public static class SessionRetainConfig
    {
        public static float IdleSeconds = 180f;
        public static float LockstepWaitingSeconds = 120f;
        public static float LobbySeconds = 120f;
        public static float LockstepPlayingSeconds = 45f;
    }

    public static class ReconnectToken
    {
        public static string Create()
        {
            return EncryptionUtility.GenerateToken(32);
        }

        public static string Hash(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return string.Empty;
            }

            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(bytes);
        }
    }

    public sealed class LoginSession
    {
        public long id;
        public string account;
        public int playerId;
        public int channelId;
        public int generation;
        public double createdAt;
        public double lastActivityAt;
        public double disconnectedAt;
        public double expireAt;
        public LoginSessionState state;
        public string tokenHash;
        public string previousHash;
        public Player player;

        public static bool IsCurrentConnection(LoginSessionState sessionState, int sessionGeneration, int sessionChannel, int guardGeneration, int messageChannel)
        {
            return sessionState == LoginSessionState.Connected
                   && sessionGeneration == guardGeneration
                   && sessionChannel == messageChannel
                   && messageChannel != 0;
        }

        public int TryRotate(string token, double now, out string nextToken)
        {
            nextToken = null;
            if (state == LoginSessionState.Kicked)
            {
                return NetError.ERR_Reconnect_Kicked;
            }

            if (state == LoginSessionState.Expired || state == LoginSessionState.Closed)
            {
                return NetError.ERR_Reconnect_SessionExpired;
            }

            if (state == LoginSessionState.Disconnected && expireAt > 0d && now >= expireAt)
            {
                state = LoginSessionState.Expired;
                return NetError.ERR_Reconnect_TokenExpired;
            }

            var hash = ReconnectToken.Hash(token);
            if (string.IsNullOrEmpty(hash))
            {
                return NetError.ERR_Reconnect_TokenInvalid;
            }

            if (!string.IsNullOrEmpty(previousHash) && previousHash == hash)
            {
                return NetError.ERR_Reconnect_TokenReplayed;
            }

            if (tokenHash != hash)
            {
                return NetError.ERR_Reconnect_TokenInvalid;
            }

            nextToken = ReconnectToken.Create();
            previousHash = tokenHash;
            tokenHash = ReconnectToken.Hash(nextToken);
            return 0;
        }
    }
}
