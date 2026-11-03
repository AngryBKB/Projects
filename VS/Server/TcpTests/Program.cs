using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using Framework.Network;

namespace TcpTests
{
    internal static class Program
    {
        private static int failed;

        private static void Main()
        {
            Run("silence timer", TestSilenceTimer);
            Run("packet half and sticky", TestPacketParser);
            Run("tcp loopback", TestTcpLoopback);
            Run("tcp connect timeout", TestConnectTimeout);

            if (failed > 0)
            {
                Console.Error.WriteLine("FAILED {0}", failed);
                Environment.ExitCode = 1;
                return;
            }

            Console.WriteLine("OK");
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

        private static void TestSilenceTimer()
        {
            var timer = new SilenceTimer(15f, 1f);
            for (var i = 0; i < 14; i++)
            {
                Assert(!timer.Tick(1f), "silence fired before 15 seconds");
            }

            Assert(timer.Tick(1f), "silence did not fire at 15 seconds");

            timer.Notify();
            Assert(!timer.Tick(30f), "a single hitch counted as more than one slice");
            for (var i = 0; i < 13; i++)
            {
                Assert(!timer.Tick(1f), "silence fired too early after notify");
            }

            Assert(timer.Tick(1f), "silence did not fire after notify");
        }

        private static void TestPacketParser()
        {
            var buffer = new CircularBuffer();
            var parser = new PacketParser(buffer);
            var stream = new MemoryStream();

            buffer.Write(new byte[] { 4, 0 }, 0, 2);
            Assert(!parser.Read(stream), "partial header was treated as a packet");

            buffer.Write(new byte[] { 0, 0, 1, 2 }, 0, 4);
            Assert(!parser.Read(stream), "partial body was treated as a packet");

            buffer.Write(new byte[] { 3, 4 }, 0, 2);
            Assert(parser.Read(stream), "complete packet was not read");
            Assert(stream.Length == 4, "packet length mismatch");
            stream.Position = 0;
            var body = new byte[4];
            _ = stream.Read(body, 0, 4);
            Assert(body[0] == 1 && body[1] == 2 && body[2] == 3 && body[3] == 4, "packet body mismatch");

            stream.SetLength(0);
            buffer.Write(new byte[] { 1, 0, 0, 0, 9, 2, 0, 0, 0, 8, 7 }, 0, 11);
            Assert(parser.Read(stream), "first sticky packet missing");
            Assert(stream.Length == 1, "first sticky length mismatch");
            stream.SetLength(0);
            Assert(parser.Read(stream), "second sticky packet missing");
            Assert(stream.Length == 2, "second sticky length mismatch");
            Assert(!parser.Read(stream), "parser invented an extra packet");

            buffer.Write(new byte[] { 0, 0, 0, 0 }, 0, 4);
            AssertThrows(() => parser.Read(stream), "zero length packet was accepted");
        }

        private static void TestTcpLoopback()
        {
            var server = new TestNetwork();
            var client = new TestNetwork();
            try
            {
                server.Setup(NetworkProtocol.Tcp);
                client.Setup(NetworkProtocol.Tcp);
                server.Accept(new IPEndPoint(IPAddress.Loopback, 0));
                Pump(server, client, 200);
                var port = ((IPEndPoint)server.localEndPoint).Port;
                Assert(port > 0, "server did not bind");

                var session = client.Connect(new IPEndPoint(IPAddress.Loopback, port));
                PumpUntil(server, client, 2000, () => session.isConnect);
                Assert(session.isConnect, "client did not connect");

                var payload = Encoding.UTF8.GetBytes("ping");
                session.Send(payload);
                PumpUntil(server, client, 2000, () => server.Messages.Count == 1);
                Assert(server.Messages.Count == 1 && server.Messages[0] == "ping", "payload mismatch");

                session.Close();
                PumpUntil(server, client, 2000, () => server.Disconnects > 0);
                Assert(server.Disconnects > 0, "server did not observe client close");
            }
            finally
            {
                server.Close();
                client.Close();
            }
        }

        private static void TestConnectTimeout()
        {
            var start = 1000L;
            Assert(!TcpSettings.IsConnectExpired(0, start + 5000, 300), "missing start was treated as timed out");
            Assert(!TcpSettings.IsConnectExpired(start, start + 299, 300), "timeout fired too early");
            Assert(TcpSettings.IsConnectExpired(start, start + 300, 300), "timeout did not fire at the deadline");
            Assert(!TcpSettings.IsConnectExpired(start, start + 300, 0), "disabled timeout still fired");
        }

        private static void Pump(NetworkBase server, NetworkBase client, int milliseconds)
        {
            var start = TcpSettings.NowMs();
            while (TcpSettings.NowMs() - start < milliseconds)
            {
                if (server != null)
                {
                    server.Update();
                }

                if (client != null)
                {
                    client.Update();
                }

                Thread.Sleep(1);
            }
        }

        private static void PumpUntil(NetworkBase server, NetworkBase client, int milliseconds, Func<bool> done)
        {
            var start = TcpSettings.NowMs();
            while (TcpSettings.NowMs() - start < milliseconds)
            {
                if (server != null)
                {
                    server.Update();
                }

                if (client != null)
                {
                    client.Update();
                }

                if (done())
                {
                    return;
                }

                Thread.Sleep(1);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception(message);
            }
        }

        private static void AssertThrows(Action action, string message)
        {
            try
            {
                action();
            }
            catch (InvalidDataException)
            {
                return;
            }

            throw new Exception(message);
        }
    }

    internal sealed class TestNetwork : NetworkBase
    {
        public readonly List<string> Messages = new List<string>();
        public readonly List<int> Errors = new List<int>();
        public int Disconnects;

        protected override Session OnCreateSession(int channelId)
        {
            var session = new TestSession(this, channelId);
            session.onError += error => Errors.Add(error);
            session.onDisconnect += () => Disconnects += 1;
            return session;
        }

        protected override void OnSessionReceive(Session session, byte[] payload, int offset, int count)
        {
            Messages.Add(Encoding.UTF8.GetString(payload, offset, count));
        }
    }

    internal sealed class TestSession : Session
    {
        public TestSession(NetworkBase network, int channelId) : base(network, channelId)
        {
        }

        public override void OnReceive(byte[] payload, int offset, int count)
        {
        }
    }
}
