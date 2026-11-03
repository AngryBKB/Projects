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
