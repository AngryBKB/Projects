using System;
using Examples;
using Framework.Network;

namespace SessionTests
{
    internal static class Program
    {
        private static int failed;

        private static void Main()
        {
            Run("rotate and replay", TestRotateAndReplay);
            Run("invalid token", TestInvalid);
            Run("retain window", TestRetainWindow);
            Run("kicked token", TestKicked);
            Run("current connection", TestCurrentConnection);
            Run("reconnect delay", TestReconnectDelay);
            Run("reconnect transitions", TestReconnectTransitions);
            if (failed > 0)
            {
                Console.Error.WriteLine("FAILED {0}", failed);
                Environment.ExitCode = 1;
                return;
            }

            Console.WriteLine("OK");
        }

        private static void TestRotateAndReplay()
        {
            var login = NewConnected();
            var first = ReconnectToken.Create();
            login.tokenHash = ReconnectToken.Hash(first);
            Assert(login.TryRotate(first, 10d, out var second) == 0, "first rotate failed");
            Assert(second != first, "token was not rotated");
            Assert(login.TryRotate(first, 10d, out _) == NetError.ERR_Reconnect_TokenReplayed, "old token was accepted");
            Assert(login.TryRotate(second, 10d, out var third) == 0, "current token was rejected");
            Assert(third != second, "second rotate kept the same token");
        }

        private static void TestInvalid()
        {
            var login = NewConnected();
            login.tokenHash = ReconnectToken.Hash(ReconnectToken.Create());
            Assert(login.TryRotate("missing", 10d, out _) == NetError.ERR_Reconnect_TokenInvalid, "wrong token was accepted");
            Assert(login.TryRotate(string.Empty, 10d, out _) == NetError.ERR_Reconnect_TokenInvalid, "empty token was accepted");
        }

        private static void TestRetainWindow()
        {
            var login = NewConnected();
            var token = ReconnectToken.Create();
            login.tokenHash = ReconnectToken.Hash(token);
            login.state = LoginSessionState.Disconnected;
            login.expireAt = 20d;
            Assert(login.TryRotate(token, 19d, out _) == 0, "token inside the retain window was rejected");

            login.state = LoginSessionState.Disconnected;
            login.expireAt = 20d;
            login.tokenHash = ReconnectToken.Hash(token);
            login.previousHash = null;
            Assert(login.TryRotate(token, 20d, out _) == NetError.ERR_Reconnect_TokenExpired, "expired retain window was accepted");
            Assert(login.state == LoginSessionState.Expired, "session stayed disconnected");
            Assert(login.TryRotate(token, 21d, out _) == NetError.ERR_Reconnect_SessionExpired, "expired session was not reported");
        }

        private static void TestKicked()
        {
            var login = NewConnected();
            login.state = LoginSessionState.Kicked;
            login.tokenHash = ReconnectToken.Hash("kept");
            Assert(login.TryRotate("kept", 10d, out _) == NetError.ERR_Reconnect_Kicked, "kicked session was not rejected");
        }

        private static void TestCurrentConnection()
        {
            Assert(LoginSession.IsCurrentConnection(LoginSessionState.Connected, 2, 7, 2, 7), "current connection was rejected");
            Assert(!LoginSession.IsCurrentConnection(LoginSessionState.Connected, 2, 7, 1, 7), "old generation was accepted");
            Assert(!LoginSession.IsCurrentConnection(LoginSessionState.Connected, 2, 8, 2, 7), "old channel was accepted");
            Assert(!LoginSession.IsCurrentConnection(LoginSessionState.Disconnected, 2, 7, 2, 7), "disconnected session was treated as current");
        }

        private static void TestReconnectDelay()
        {
            Assert(Math.Abs(ReconnectPolicy.DelaySeconds(0, 0f) - 1f) < 0.0001f, "first delay");
            Assert(Math.Abs(ReconnectPolicy.DelaySeconds(1, 0f) - 2f) < 0.0001f, "second delay");
            Assert(Math.Abs(ReconnectPolicy.DelaySeconds(2, 0f) - 4f) < 0.0001f, "third delay");
            Assert(Math.Abs(ReconnectPolicy.DelaySeconds(3, 0f) - 8f) < 0.0001f, "fourth delay");
            Assert(Math.Abs(ReconnectPolicy.DelaySeconds(4, 0f) - 10f) < 0.0001f, "fifth delay");
            Assert(Math.Abs(ReconnectPolicy.DelaySeconds(5, 0f) - 15f) < 0.0001f, "sixth delay");
            Assert(Math.Abs(ReconnectPolicy.DelaySeconds(9, 0f) - 15f) < 0.0001f, "later delay was not capped");
            Assert(Math.Abs(ReconnectPolicy.DelaySeconds(0, 1f) - 1.2f) < 0.0001f, "jitter was not applied");
            Assert(Math.Abs(ReconnectPolicy.DelaySeconds(-1, -1f) - 1f) < 0.0001f, "negative input was not clamped");
            Assert(ReconnectPolicy.TotalSeconds == 120f, "reconnect budget changed");
        }

        private static void TestReconnectTransitions()
        {
            Assert(ReconnectPolicy.CanTransition(ConnectionState.Connected, ConnectionState.Reconnecting), "connected could not reconnect");
            Assert(!ReconnectPolicy.CanTransition(ConnectionState.Connected, ConnectionState.Authenticating), "connected skipped to authenticating");
            Assert(ReconnectPolicy.CanTransition(ConnectionState.Reconnecting, ConnectionState.Authenticating), "reconnect could not authenticate");
            Assert(ReconnectPolicy.CanTransition(ConnectionState.Authenticating, ConnectionState.Restoring), "auth could not restore");
            Assert(ReconnectPolicy.CanTransition(ConnectionState.Restoring, ConnectionState.Connected), "restore could not finish");
            Assert(ReconnectPolicy.CanTransition(ConnectionState.Authenticating, ConnectionState.SessionExpired), "expired session was not terminal");
            Assert(ReconnectPolicy.CanTransition(ConnectionState.Reconnecting, ConnectionState.Kicked), "kicked reconnect was not terminal");
            Assert(!ReconnectPolicy.CanTransition(ConnectionState.Kicked, ConnectionState.Reconnecting), "kicked session started another reconnect");
            Assert(ReconnectPolicy.IsTerminalReconnectError(NetError.ERR_Reconnect_TokenReplayed), "replay was retryable");
            Assert(!ReconnectPolicy.IsTerminalReconnectError(0), "success was terminal");
        }

        private static LoginSession NewConnected()
        {
            return new LoginSession
            {
                id = 1,
                state = LoginSessionState.Connected,
                generation = 1
            };
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                Console.WriteLine("PASS {0}", name);
            }
            catch (Exception e)
            {
                failed += 1;
                Console.Error.WriteLine("FAIL {0}: {1}", name, e.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception(message);
            }
        }
    }
}
