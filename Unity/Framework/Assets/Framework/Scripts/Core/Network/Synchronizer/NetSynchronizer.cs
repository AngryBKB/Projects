using System;
using System.Collections.Concurrent;

namespace Framework.Core
{
    public class NetSynchronizer
    {
        private readonly Service service;
        private readonly ConcurrentQueue<NetSyncArgs> syncArgs = new ConcurrentQueue<NetSyncArgs>();

        public NetSynchronizer(Service service)
        {
            this.service = service;
        }

        public void Add(NetSyncArgs args)
        {
            syncArgs.Enqueue(args);
        }

        public void Update()
        {
            while (true)
            {
                if (!syncArgs.TryDequeue(out var a))
                {
                    break;
                }

                switch (a.operation)
                {
                    case NetOperation.AcceptStart:
                        service.AcceptAsync();
                        break;
                    case NetOperation.AcceptEnd:
                        service.OnAcceptComplete();
                        break;
                    case NetOperation.ConnetStart:
                    {
                        var channel = service.GetChannel(a.id);
                        if (channel != null)
                        {
                            channel.ConnectAsync();
                        }
                    }
                        break;
                    case NetOperation.ConnectEnd:
                    {
                        var channel = service.GetChannel(a.id);
                        if (channel != null)
                        {
                            channel.OnConnectCompelete();
                        }
                    }
                        break;
                    case NetOperation.SendStart:
                    {
                        var channel = service.GetChannel(a.id);
                        if (channel != null)
                        {
                            channel.SendAsync();
                        }
                    }
                        break;
                    case NetOperation.SendEnd:
                    {
                        var channel = service.GetChannel(a.id);
                        if (channel != null)
                        {
                            channel.OnSendComplete();
                        }
                    }
                        break;
                    case NetOperation.ReceiveStart:
                    {
                        var channel = service.GetChannel(a.id);
                        if (channel != null)
                        {
                            channel.ReceiveAsync();
                        }
                    }
                        break;
                    case NetOperation.ReceiveEnd:
                    {
                        var channel = service.GetChannel(a.id);
                        if (channel != null)
                        {
                            channel.OnReceiveComplete();
                        }
                    }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
    }
}