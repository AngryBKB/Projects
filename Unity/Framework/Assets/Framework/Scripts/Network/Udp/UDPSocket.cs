using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace Framework.Network
{
    internal static class UDPSocket
    {
        public const int Mtu = 1400;

        public static Socket Create(AddressFamily family)
        {
            var socket = new Socket(family, SocketType.Dgram, ProtocolType.Udp);
            socket.Blocking = false;
            DisableConnReset(socket);

            try
            {
                socket.ReceiveBufferSize = 1024 * 1024;
                socket.SendBufferSize = 1024 * 1024;
            }
            catch (SocketException)
            {
            }

            return socket;
        }

        public static bool TryReceiveFrom(Socket socket, byte[] buffer, ref EndPoint remote, out ArraySegment<byte> data)
        {
            data = default;
            try
            {
                if (!socket.Poll(0, SelectMode.SelectRead))
                {
                    return false;
                }

                var size = socket.ReceiveFrom(buffer, 0, buffer.Length, SocketFlags.None, ref remote);
                data = new ArraySegment<byte>(buffer, 0, size);
                return true;
            }
            catch (SocketException e)
            {
                if (e.SocketErrorCode == SocketError.WouldBlock)
                {
                    return false;
                }

                throw;
            }
        }

        public static bool TryReceive(Socket socket, byte[] buffer, out ArraySegment<byte> data)
        {
            data = default;
            try
            {
                if (!socket.Poll(0, SelectMode.SelectRead))
                {
                    return false;
                }

                var size = socket.Receive(buffer, 0, buffer.Length, SocketFlags.None);
                data = new ArraySegment<byte>(buffer, 0, size);
                return true;
            }
            catch (SocketException e)
            {
                if (e.SocketErrorCode == SocketError.WouldBlock)
                {
                    return false;
                }

                throw;
            }
        }

        public static bool TrySendTo(Socket socket, ArraySegment<byte> data, EndPoint remote)
        {
            try
            {
                if (!socket.Poll(0, SelectMode.SelectWrite))
                {
                    return false;
                }

                socket.SendTo(data.Array, data.Offset, data.Count, SocketFlags.None, remote);
                return true;
            }
            catch (SocketException e)
            {
                if (e.SocketErrorCode == SocketError.WouldBlock)
                {
                    return false;
                }

                throw;
            }
        }

        public static bool TrySend(Socket socket, ArraySegment<byte> data)
        {
            try
            {
                if (!socket.Poll(0, SelectMode.SelectWrite))
                {
                    return false;
                }

                socket.Send(data.Array, data.Offset, data.Count, SocketFlags.None);
                return true;
            }
            catch (SocketException e)
            {
                if (e.SocketErrorCode == SocketError.WouldBlock)
                {
                    return false;
                }

                throw;
            }
        }

        public static IPEndPoint Clone(EndPoint endPoint)
        {
            var ip = (IPEndPoint)endPoint;
            return new IPEndPoint(ip.Address, ip.Port);
        }

        private static void DisableConnReset(Socket socket)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return;
            }

            const uint iocIn = 0x80000000;
            const uint iocVendor = 0x18000000;
            const int sioUdpConnreset = unchecked((int)(iocIn | iocVendor | 12));
            socket.IOControl(sioUdpConnreset, new byte[] { 0x00 }, null);
        }
    }
}
