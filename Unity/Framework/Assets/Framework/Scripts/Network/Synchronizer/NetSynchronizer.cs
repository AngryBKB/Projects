using System;
using System.Collections.Concurrent;

namespace Framework.Network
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
            var count = syncArgs.Count;
            while (count > 0)
            {
                count -= 1;
                if (!syncArgs.TryDequeue(out var args))
                {
                    break;
                }

                switch (args.operation)
                {
                    case NetOperation.AcceptStart:
                        service.AcceptAsync();
                        break;
                    case NetOperation.AcceptEnd:
                        service.OnAcceptComplete();
                        break;
                    case NetOperation.ConnectStart:
                    {
                        if (service.TryGetChannel(args.id, out var channel))
                        {
                            channel.ConnectAsync();
                        }
                    }
                        break;
                    case NetOperation.ConnectEnd:
                    {
                        if (service.TryGetChannel(args.id, out var channel))
                        {
                            channel.OnConnectComplete();
                        }
                    }
                        break;
                    case NetOperation.SendStart:
                    {
                        if (service.TryGetChannel(args.id, out var channel))
                        {
                            channel.SendAsync();
                        }
                    }
                        break;
                    case NetOperation.SendEnd:
                    {
                        if (service.TryGetChannel(args.id, out var channel))
                        {
                            channel.OnSendComplete();
                        }
                    }
                        break;
                    case NetOperation.ReceiveStart:
                    {
                        if (service.TryGetChannel(args.id, out var channel))
                        {
                            channel.ReceiveAsync();
                        }
                    }
                        break;
                    case NetOperation.ReceiveEnd:
                    {
                        if (service.TryGetChannel(args.id, out var channel))
                        {
                            channel.OnReceiveComplete();
                        }
                    }
                        break;
                    case NetOperation.CloseChannel:
                    {
                        service.OnCloseChannel(args.id);
                    }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            isInUpdate = false;
        }

        public void Dispose()
        {
            syncArgs.Clear();
        }
    }
}