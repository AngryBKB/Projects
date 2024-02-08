using System;
using System.Collections.Concurrent;

namespace Framework.Core
{
    internal class NetSynchronizer
    {
        private readonly Service service;
        private readonly ConcurrentQueue<NetSyncArgs> syncArgs = new ConcurrentQueue<NetSyncArgs>();

        private bool isInUpdate;
        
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
            if (isInUpdate)
            {
                return;
            }

            isInUpdate = true;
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
                        if (service.TryGetChannel(a.id, out var channel))
                        {
                            channel.ConnectAsync();
                        }
                    }
                        break;
                    case NetOperation.ConnectEnd:
                    {
                        if (service.TryGetChannel(a.id, out var channel))
                        {
                            channel.OnConnectCompelete();
                        }
                    }
                        break;
                    case NetOperation.SendStart:
                    {
                        if (service.TryGetChannel(a.id, out var channel))
                        {
                            channel.SendAsync();
                        }
                    }
                        break;
                    case NetOperation.SendEnd:
                    {
                        if (service.TryGetChannel(a.id, out var channel))
                        {
                            channel.OnSendComplete();
                        }
                    }
                        break;
                    case NetOperation.ReceiveStart:
                    {
                        if (service.TryGetChannel(a.id, out var channel))
                        {
                            channel.ReceiveAsync();
                        }
                    }
                        break;
                    case NetOperation.ReceiveEnd:
                    {
                        if (service.TryGetChannel(a.id, out var channel))
                        {
                            channel.OnReceiveComplete();
                        }
                    }
                        break;
                    case NetOperation.CloseChannel:
                    {
                        service.OnCloseChannel(a.id);
                    }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            isInUpdate = false;
        }
    }
}