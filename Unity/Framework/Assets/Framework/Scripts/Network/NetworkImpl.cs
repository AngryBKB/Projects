using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Framework.Logger;
using Framework.Core.Game;

namespace Framework.Network
{
    public class NetworkImpl
    {
        private Service service;
        private readonly Dictionary<int, Session> sessions = new Dictionary<int, Session>();

        public event Action<Session> onSessionAccept;
        public IMessageSerializer serializer;
        public IMessageDispatcher dispatcher;
        public Func<int, Session> onCreateNewSession;
        public Action<Session> onSessionDestroy;

        private bool isClosed;

        public void Setup(NetworkProtocol protocol)
        {
            isClosed = false;
            switch (protocol)
            {
                case NetworkProtocol.Tcp:
                    service = new TCPService(NetworkID.NextSafe());
                    break;
                case NetworkProtocol.Udp:
                default:
                    throw new ArgumentOutOfRangeException();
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
            if (onSessionAccept != null)
            {
                onSessionAccept(session);
            }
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
            }
        }

        private void OnRead(int channelId, MemoryStream stream)
        {
            if (sessions.TryGetValue(channelId, out var session))
            {
                var code = serializer.Deserialize(stream, out var value);
                DispatchMessage(session, code, value);
            }
        }
        
        private void DispatchMessage(Session session, ushort code, object value)
        {
            if (value is IRequest request)
            {
                if (dispatcher != null)
                {
                    dispatcher.Request(session, code, request);
                }

                session.OnRequest(request);
            }
            else if (value is IResponse response)
            {
                if (dispatcher != null)
                {
                    dispatcher.Response(session, code, response);
                }
                
                session.OnResponse(response);
            }
            else if (value is IMessage message)
            {
                if (dispatcher != null)
                {
                    dispatcher.Message(session, code, message);
                }
                
                session.OnMessage(message);
            }
            else
            {
                var type = value == null ? "null" : value.GetType().FullName;
                Log.Error("message error {0} {1}", value, type);
            }
        }

        private void OnError(int channelId)
        {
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
                if (onCreateNewSession != null)
                {
                    session = onCreateNewSession(channelId);
                }
                else
                {
                    session = new Session(this, channelId, null);
                }
                
                sessions.Add(channelId, session);
            }

            return session;
        }

        public void Update()
        {
            service.Update();
        }

        public void Send(int channelId, IRequest request)
        {
            var stream = service.pool.Get();

            serializer.Serialize(request, stream);
            stream.Seek(0, SeekOrigin.Begin);
            service.Send(channelId, stream);

            service.pool.Release(stream);
        }

        public void Send(int channelId, IMessage message)
        {
            var stream = service.pool.Get();

            serializer.Serialize(message, stream);
            stream.Seek(0, SeekOrigin.Begin);
            service.Send(channelId, stream);

            service.pool.Release(stream);
        }
        
        public void Send(int channelId, IResponse response)
        {
            var stream = service.pool.Get();

            serializer.Serialize(response, stream);
            stream.Seek(0, SeekOrigin.Begin);
            service.Send(channelId, stream);

            service.pool.Release(stream);
        }

        public void CloseChannel(int channelId, bool immediate = false)
        {
            service.CloseChannel(channelId, immediate);
            if (sessions.TryGetValue(channelId, out var session))
            {
                sessions.Remove(channelId);
                session.Dispose();

                if (onSessionDestroy != null)
                {
                    onSessionDestroy(session);
                }
                else
                {
                    session.DestroyInternal();
                }
            }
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