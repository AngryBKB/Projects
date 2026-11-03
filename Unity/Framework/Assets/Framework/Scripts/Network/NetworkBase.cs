using System;
using System.IO;
using System.Net;
using Framework.Logger;
using System.Collections.Generic;

namespace Framework.Network
{
    public abstract class NetworkBase
    {
        private Service service;
        private readonly Dictionary<int, Session> sessions = new Dictionary<int, Session>();

        public bool disconnectOnReadError = true;

        public EndPoint localEndPoint
        {
            get
            {
                return service != null ? service.localEndPoint : null;
            }
        }

        public void Setup(NetworkProtocol protocol)
        {
            switch (protocol)
            {
                case NetworkProtocol.Tcp:
                    service = new TCPService();
                    break;
                case NetworkProtocol.Kcp:
                    service = new KCPService();
                    break;
                case NetworkProtocol.Udp:
                    //Log.Warning("UDP code was AI-generated and has not been tested.");
                    service = new UDPService();
                    break;
                default:
                    throw new NotImplementedException(protocol.ToString());
            }

            service.onAccept += OnAccept;
            service.onConnect += OnConnect;
            service.onDisconnect += OnDisconnect;
            service.onRead += OnRead;
            service.onError += OnError;
        }

        public void Accept(string address, int port)
        {
            service.Accept(address, port);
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
        
        public Session Connect(string address, int port)
        {
            var channel = service.Connect(address, port);
            return CreateSession(channel.id);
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

        private void OnDisconnect(int channelId)
        {
            if (sessions.TryGetValue(channelId, out var session))
            {
                OnSessionDisconnect(session);
                session.OnDisconnect();
                
                OnDisposeSession(session);
                session.Dispose();

                sessions.Remove(channelId);
            }
        }
        
        protected virtual void OnSessionDisconnect(Session session)
        {
            
        }

        protected virtual void OnDisposeSession(Session session)
        {
            
        }

        private void OnRead(int channelId, MemoryStream stream)
        {
            try
            {
                if (sessions.TryGetValue(channelId, out var session) && stream.TryGetBuffer(out var buffer))
                {
                    session.OnReceive(buffer.Array, buffer.Offset, buffer.Count);
                    OnSessionReceive(session, buffer.Array, buffer.Offset, buffer.Count);
                }
            }
            catch (Exception e)
            {
                Log.Exception(e);

                if (disconnectOnReadError)
                {
                    CloseChannel(channelId);
                }
            }
        }

        protected virtual void OnSessionReceive(Session session, byte[] payload, int offset, int count)
        {
            
        }

        private void OnError(int channelId, int error)
        {
            if (sessions.TryGetValue(channelId, out var session))
            {
                session.OnError(error);
            }
        }

        public bool ChannelIsConnect(int channelId)
        {
            return service.CheckIsConnect(channelId);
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
        }

        public void CloseAllChannel(bool immediate = false)
        {
            service.CloseAllChannel(immediate);
        }

        public void Close()
        {
            if (service != null)
            {
                service.Close();
                service = null;
            }

            sessions.Clear();
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            if (service != null)
            {
                builder.AppendFormat("service:{0}\n", service.GetType());
                builder.AppendFormat("accept:{0}\n", service.localEndPoint);
            }
            else
            {
                builder.AppendLine("service:null");
            }

            builder.AppendFormat("\nsessions({0}):\n", sessions.Count);
            foreach (var session in sessions.Values)
            {
                builder.AppendFormat("channelId:{0}   isConnect:{1}", session.channelId, session.isConnect);
                if (service != null)
                {
                    var channel = service.GetChannel(session.channelId);
                    builder.AppendFormat("   ip:{0}", channel.remoteEndPoint);
                }
                else
                {
                    builder.AppendFormat("\n");
                }
            }
        }
#endif
    }
}