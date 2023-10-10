using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace Framework.Core
{
    public class Network
    {
        private Service connectService;
        private readonly Dictionary<int, Service> services = new Dictionary<int, Service>();
        private readonly Dictionary<int, Dictionary<int, Session>> allSessions = new Dictionary<int, Dictionary<int, Session>>();
        public event Func<Service, int, Session> onCreateSession;

        public readonly NetworkProtocol protocol;

        public Network(NetworkProtocol protocol)
        {
            this.protocol = protocol;
        }

        private Service CreateService()
        {
            Service service;
            switch (protocol)
            {
                case NetworkProtocol.Tcp:
                    service = new TCPService(NetworkID.GenerateIDSafe());
                    break;
                case NetworkProtocol.Udp:
                    service = null;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (service != null)
            {
                service.onAccept += OnAccept;
                service.onConnect += OnConnect;
                service.onRead += OnRead;
                service.onDisconnect += OnDisconnect;     
            }
            
            return service;
        }

        public Service Accept(EndPoint point)
        {
            var service = CreateService();
           
            service.Accept(point);
            
            services.Add(service.id, service);
            return service;
        }

        public Session Connect(EndPoint point)
        {
            if (connectService == null)
            {
                connectService = CreateService();
            }

            var channel = connectService.Connect(point);
            return CreateSession(connectService, channel.id);
        }

        private void OnAccept(Service service, int channelId)
        {
            CreateSession(service, channelId);
        }

        private void OnConnect(Service service, int channelId)
        {
            var session = CreateSession(service, channelId);
            session.OnConnect();
        }

        private void OnRead(Service service, int channelId, MemoryStream stream)
        {
            if (TryGetSession(service.id, channelId, out var session))
            {
                session.OnRead(stream);
            }
        }

        private void OnDisconnect(Service service, int channelId)
        {
            if (!allSessions.TryGetValue(service.id, out var sessions))
            {
                return;
            }

            if (sessions.TryGetValue(channelId, out var session))
            {
                sessions.Remove(channelId);
                session.OnDisconnect();
                session.Dispose();
            }           
        }

        private Session CreateSession(Service service, int channelId)
        {
            var serviceId = service.id;
            if (!allSessions.TryGetValue(serviceId, out var sessions))
            {
                sessions = new Dictionary<int, Session>();
                allSessions.Add(serviceId, sessions);
            }

            if (!sessions.TryGetValue(channelId, out var session))
            {
                session = OnCreateSession(service, channelId);
                session.Init();
                sessions.Add(channelId, session);
            }

            return session;
        }

        private Session OnCreateSession(Service service, int channelId)
        {
            if (onCreateSession != null)
            {
                return onCreateSession.Invoke(service, channelId);
            }
            
            return new Session(service, channelId);
        }

        private bool TryGetSession(int serviceId, int channelId, out Session session)
        {
            if (allSessions.TryGetValue(serviceId, out var sessions))
            {
                if (sessions.TryGetValue(channelId, out session))
                {
                    return true;
                }
            }
            
            session = null;
            return false;
        }

        public void Update()
        {
            if (connectService != null)
            {
                connectService.Update();
            }
            
            foreach (var service in services.Values)
            {
                service.Update();
            }
        }

        public void GetSessions(List<Session> s)
        {
            foreach (var sessions in allSessions.Values)
            {
                foreach (var session in sessions.Values)
                {
                    s.Add(session);
                }
            }
        }

        public void Dispose()
        {
            foreach (var sessions in allSessions.Values)
            {
                foreach (var session in sessions.Values)
                {
                    session.Dispose();
                }
            }
            
            allSessions.Clear();

            if (connectService != null)
            {
                connectService.Dispose();
                connectService = null;
            }
            
            foreach (var service in services.Values)
            {
                service.Dispose();
            }
            
            services.Clear();
        }
    }
}