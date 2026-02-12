using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace Framework.Network
{
    public abstract class NetworkBase
    {
        private Service service;
        private readonly Dictionary<int, Session> sessions = new Dictionary<int, Session>();

        public bool disconnectOnReadError = true;
        private bool isClosed;

        public void Setup(NetworkProtocol protocol)
        {
            isClosed = false;
            switch (protocol)
            {
                case NetworkProtocol.Tcp:
                    service = new TCPService();
                    break;
                case NetworkProtocol.Kcp:
                    service = new KCPService();
                    break;
                case NetworkProtocol.Udp:
                default:
                    throw new NotImplementedException(protocol.ToString());
            }

            service.onAccept += OnAccept;
            service.onConnect += OnConnect;
            service.onRead += OnRead;
            service.onError += OnError;
        }

        public void Accept(EndPoint point)
        {
            service.Accept(point);
        }

        private void OnAccept(int channelId)
        {
            var session = CreateSession(channelId);
            session.OnAccept();
            
            OnSessionAccept(session);
        }

        protected virtual void OnSessionAccept(Session session)
        {
            
        }

        public Session Connect(EndPoint point)
        {
            var channel = service.Connect(point);
            return CreateSession(channel.id);
        }

        private void OnConnect(int channelId)
        {
            if (sessions.TryGetValue(channelId, out var session))
            {
                session.OnConnect();
                OnSessionConnect(session);
            }
        }

        protected virtual void OnSessionConnect(Session session)
        {
            
        }

        private void OnRead(int channelId, MemoryStream stream)
        {
            if (sessions.TryGetValue(channelId, out var session) && stream.TryGetBuffer(out var buffer))
            {
                OnSessionReceive(session, buffer.Array, buffer.Offset, buffer.Count);
                session.OnReceive(buffer.Array, buffer.Offset, buffer.Count);
            }
        }

        protected virtual void OnSessionReceive(Session session, byte[] payload, int offset, int count)
        {
            
        }

        private void OnError(int channelId, int error)
        {
            if (error == NetError.ERR_TCPReadError && !disconnectOnReadError)
            {
                return;
            }
            
            if (sessions.TryGetValue(channelId, out var session))
            {
                session.OnDisconnect();
                CloseChannel(channelId, true);
            }
        }

        private Session CreateSession(int channelId)
        {
            if (!sessions.TryGetValue(channelId, out var session))
            {
                session = OnCreateSession(channelId);
                if (session == null)
                {
                    throw new Exception("session is null");
                }
                
                sessions.Add(channelId, session);
            }

            return session;
        }

        protected abstract Session OnCreateSession(int channelId);

        public void Update()
        {
            service.Update();
        }

        public void Send(int channelId, MemoryStream stream)
        {
            service.Send(channelId, stream);
        }
        
        public void Send(int channelId, byte[] payload)
        {
            service.Send(channelId, payload, 0, payload.Length);
        }

        public void Send(int channelId, byte[] payload, int offset, int count)
        {
            service.Send(channelId, payload, offset, count);
        }

        public void CloseChannel(int channelId, bool immediate = false)
        {
            service.CloseChannel(channelId, immediate);
            if (sessions.TryGetValue(channelId, out var session))
            {
                sessions.Remove(channelId);
                
                OnDisposeSession(session);
                session.Dispose();
            }
        }

        public void CloseAllChannels(bool immediate = false)
        {
            var list = new List<int>(sessions.Keys);
            foreach (var l in list)
            {
                CloseChannel(l, immediate);
            }
        }

        protected virtual void OnDisposeSession(Session session)
        {
            
        }

        public void Close()
        {
            if (isClosed)
            {
                return;
            }

            isClosed = true;
            foreach (var session in sessions.Values)
            {
                session.Dispose();
            }
            
            sessions.Clear();

            if (service != null)
            {
                service.Dispose();
                service = null;
            }
        }
    }
}