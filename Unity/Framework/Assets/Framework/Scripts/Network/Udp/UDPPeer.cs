using System;
using System.Collections.Generic;
using System.Diagnostics;
using Framework.Pool;

namespace Framework.Network
{
    internal sealed class UDPPeer
    {
        public const int HeaderSize = 9;
        public const int MaxPayload = 1200;
        public const int WindowSize = 32;
        public const int RtoMs = 200;
        public const int TimeoutMs = 10000;
        public const int KeepAliveMs = 1000;

        public const byte FlagSyn = 1;
        public const byte FlagAck = 2;
        public const byte FlagData = 4;
        public const byte FlagFin = 8;

        private readonly Action<ArraySegment<byte>> rawSend;
        private readonly Action<ArraySegment<byte>> onPayload;
        private readonly Action onConnected;
        private readonly Action onDisconnected;
        private readonly Action onWindow;

        private readonly Dictionary<uint, SendItem> pending = new Dictionary<uint, SendItem>();
        private readonly Dictionary<uint, byte[]> recvBuffer = new Dictionary<uint, byte[]>();
        private readonly byte[] encodeBuffer = new byte[HeaderSize + MaxPayload];
        private readonly Stopwatch watch = Stopwatch.StartNew();

        private uint sendSeq;
        private uint recvNext;
        private bool synSent;
        private bool connected;
        private bool closed;
        private long lastRecvMs;
        private long lastSendMs;
        private long lastSynMs;

        public bool isConnected
        {
            get { return connected; }
        }

        public UDPPeer(Action<ArraySegment<byte>> rawSend, Action<ArraySegment<byte>> onPayload, Action onConnected, Action onDisconnected, Action onWindow)
        {
            this.rawSend = rawSend;
            this.onPayload = onPayload;
            this.onConnected = onConnected;
            this.onDisconnected = onDisconnected;
            this.onWindow = onWindow;
            lastRecvMs = Now();
        }

        public void Connect()
        {
            synSent = true;
            lastSynMs = 0;
            SendControl(FlagSyn);
        }

        public void OnInput(ArraySegment<byte> datagram)
        {
            if (closed || datagram.Count < HeaderSize)
            {
                return;
            }

            var flags = datagram.Array[datagram.Offset];
            var seq = ReadUInt32(datagram.Array, datagram.Offset + 1);
            var ack = ReadUInt32(datagram.Array, datagram.Offset + 5);
            lastRecvMs = Now();

            HandleAck(ack);

            if ((flags & FlagFin) != 0)
            {
                SendControl(FlagAck | FlagFin);
                Disconnect(true);
                return;
            }

            if ((flags & FlagSyn) != 0)
            {
                if (synSent)
                {
                    if (!connected)
                    {
                        connected = true;
                        SendControl(FlagAck);
                        if (onConnected != null)
                        {
                            onConnected.Invoke();
                        }
                    }
                }
                else
                {
                    SendControl(FlagSyn | FlagAck);
                    if (!connected)
                    {
                        connected = true;
                        if (onConnected != null)
                        {
                            onConnected.Invoke();
                        }
                    }
                }
            }

            if ((flags & FlagData) != 0)
            {
                if (!connected)
                {
                    connected = true;
                    if (onConnected != null)
                    {
                        onConnected.Invoke();
                    }
                }

                var payloadCount = datagram.Count - HeaderSize;
                if (payloadCount > 0)
                {
                    HandleData(seq, datagram.Array, datagram.Offset + HeaderSize, payloadCount);
                }

                SendControl(FlagAck);
            }
        }

        public bool TrySendPayload(ArraySegment<byte> payload)
        {
            if (!connected || closed || payload.Count <= 0 || pending.Count >= WindowSize)
            {
                return false;
            }

            var size = payload.Count;
            if (size > MaxPayload)
            {
                size = MaxPayload;
            }

            var seq = sendSeq;
            sendSeq += 1;

            encodeBuffer[0] = FlagData | FlagAck;
            WriteUInt32(encodeBuffer, 1, seq);
            WriteUInt32(encodeBuffer, 5, recvNext);
            Buffer.BlockCopy(payload.Array, payload.Offset, encodeBuffer, HeaderSize, size);

            var datagram = new byte[HeaderSize + size];
            Buffer.BlockCopy(encodeBuffer, 0, datagram, 0, datagram.Length);
            pending[seq] = new SendItem { seq = seq, datagram = datagram, lastSendMs = Now() };
            SendRaw(datagram);
            return true;
        }

        public void Tick()
        {
            if (closed)
            {
                return;
            }

            var now = Now();
            if (now - lastRecvMs >= TimeoutMs)
            {
                Disconnect(true);
                return;
            }

            if (!connected && synSent && now - lastSynMs >= RtoMs)
            {
                lastSynMs = now;
                SendControl(FlagSyn);
            }

            if (connected)
            {
                foreach (var item in pending.Values)
                {
                    if (now - item.lastSendMs >= RtoMs)
                    {
                        item.lastSendMs = now;
                        SendRaw(item.datagram);
                    }
                }

                if (now - lastSendMs >= KeepAliveMs)
                {
                    SendControl(FlagAck);
                }
            }
        }

        public void Disconnect(bool notify)
        {
            if (closed)
            {
                return;
            }

            closed = true;
            connected = false;
            for (var i = 0; i < 5; i++)
            {
                SendControl(FlagFin | FlagAck);
            }

            if (notify && onDisconnected != null)
            {
                onDisconnected.Invoke();
            }
        }

        private void HandleAck(uint ack)
        {
            if (pending.Count == 0)
            {
                return;
            }

            var removed = false;
            var keys = ListPool<uint>.Get();
            foreach (var seq in pending.Keys)
            {
                if (SeqDiff(seq, ack) < 0)
                {
                    keys.Add(seq);
                }
            }

            for (var i = 0; i < keys.Count; i++)
            {
                pending.Remove(keys[i]);
                removed = true;
            }

            ListPool<uint>.Release(keys);

            if (removed && onWindow != null)
            {
                onWindow.Invoke();
            }
        }

        private void HandleData(uint seq, byte[] source, int offset, int count)
        {
            var diff = SeqDiff(seq, recvNext);
            if (diff < 0)
            {
                return;
            }

            if (diff == 0)
            {
                Deliver(source, offset, count);
                recvNext += 1;
                while (recvBuffer.TryGetValue(recvNext, out var buffered))
                {
                    recvBuffer.Remove(recvNext);
                    Deliver(buffered, 0, buffered.Length);
                    recvNext += 1;
                }

                return;
            }

            if (diff < WindowSize && !recvBuffer.ContainsKey(seq))
            {
                var copy = new byte[count];
                Buffer.BlockCopy(source, offset, copy, 0, count);
                recvBuffer.Add(seq, copy);
            }
        }

        private void Deliver(byte[] source, int offset, int count)
        {
            if (onPayload != null)
            {
                onPayload.Invoke(new ArraySegment<byte>(source, offset, count));
            }
        }

        private void SendControl(byte flags)
        {
            encodeBuffer[0] = flags;
            WriteUInt32(encodeBuffer, 1, sendSeq);
            WriteUInt32(encodeBuffer, 5, recvNext);
            var datagram = new byte[HeaderSize];
            Buffer.BlockCopy(encodeBuffer, 0, datagram, 0, HeaderSize);
            SendRaw(datagram);
        }

        private void SendRaw(byte[] datagram)
        {
            lastSendMs = Now();
            if (rawSend != null)
            {
                rawSend.Invoke(new ArraySegment<byte>(datagram, 0, datagram.Length));
            }
        }

        private long Now()
        {
            return watch.ElapsedMilliseconds;
        }

        private static int SeqDiff(uint a, uint b)
        {
            return (int)(a - b);
        }

        private static void WriteUInt32(byte[] buffer, int offset, uint value)
        {
            buffer[offset] = (byte)(value & 0xff);
            buffer[offset + 1] = (byte)((value >> 8) & 0xff);
            buffer[offset + 2] = (byte)((value >> 16) & 0xff);
            buffer[offset + 3] = (byte)((value >> 24) & 0xff);
        }

        private static uint ReadUInt32(byte[] buffer, int offset)
        {
            return (uint)(buffer[offset] | (buffer[offset + 1] << 8) | (buffer[offset + 2] << 16) | (buffer[offset + 3] << 24));
        }

        private class SendItem
        {
            public uint seq;
            public byte[] datagram;
            public long lastSendMs;
        }
    }
}
