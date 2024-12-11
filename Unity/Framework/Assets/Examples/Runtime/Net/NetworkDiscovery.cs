using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Framework.Core;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public class NetworkDiscovery : MonoSingleton<NetworkDiscovery>
    {
        [SerializeField]
        private int broadcastPort = 42222;

        [SerializeField]
        private int broadcastKey = 2222;

        [SerializeField]
        private int broadcastVersion = 1;

        [SerializeField, Min(1)]
        private int broadcastInterval = 1000;
        
        [SerializeField, Min(0)]
        private float maxFindTime = 5;

        private readonly List<NetworkResponseData> responseDatas = new List<NetworkResponseData>(16);
        public event Action<List<NetworkResponseData>> onReceiveResponse;
        public event Func<NetworkBroadcastData, byte[]> onReceiveBroadcast; 

        private float time;

        private int listenPort;
        private Thread broadcastThread;
        private Thread listenForBroadcastThread;
        private Thread listenForResponseThread;

        private void Start()
        {
            onReceiveBroadcast += (data) =>
            {
                return new byte[1] { 2 };
            };
        }

        private void Update()
        {
            if (time > 0)
            {
                time -= Time.deltaTime;
                if (time <= 0)
                {
                    EndFindServer();
                }
            }
        }

        [ContextMenu("StartServer")]
        public void StartServer()
        {
            if (listenForBroadcastThread != null)
            {
                listenForBroadcastThread.Abort();
            }
            
            listenForBroadcastThread = new Thread(ListenForBroadcast);
            listenForBroadcastThread.Start();
        }

        [ContextMenu("FindServer")]
        public void TestFindServer()
        {
            onReceiveResponse = null;
            onReceiveResponse += datas =>
            {
                var sb = new StringBuilder();
                foreach (var data in datas)
                {
                    sb.Clear();
                    sb.AppendFormat("{0}:{1} bytes:", data.ip, data.port);

                    if (data.bytes != null)
                    {
                        foreach (var b in data.bytes)
                        {

                            sb.AppendFormat("{0},", b);
                        }
                    }

                    Log.Error(sb.ToString());
                }
            };
            
            var bytesToSend = new byte[1] { 1 };
            FindServer(bytesToSend);
        }

        public void FindServer(byte[] bytesToSend = null)
        {
            if (time > 0)
            {
                Log.Error("is searching for servers");
                return;
            }
            
            time = maxFindTime;
            responseDatas.Clear();

            listenPort = NetworkHelper.GetUsablePort();

            if (listenForResponseThread != null)
            {
                listenForResponseThread.Abort();
            }

            listenForResponseThread = new Thread(ListenForResponse);
            listenForResponseThread.Start();

            if (broadcastThread != null)
            {
                broadcastThread.Abort();
            }
            
            broadcastThread = new Thread(Broadcasts);
            broadcastThread.Start(bytesToSend);
        }

        public void EndFindServer()
        {
            time = 0;
            if (broadcastThread != null)
            {
                broadcastThread.Abort();
                broadcastThread = null;
            }
            
            if (listenForResponseThread != null)
            {
                listenForResponseThread.Abort();
                listenForResponseThread = null;
            }

            if (onReceiveResponse != null)
            {
                onReceiveResponse(responseDatas);
                responseDatas.Clear();
            }
        }

        private void Broadcasts(object obj)
        {
            var udpClient = new UdpClient();
            udpClient.EnableBroadcast = true;
            
            try
            {
                var bytesToSend = (byte[]) obj;
                var broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, broadcastPort);
                
                byte[] bytes;
                {
                    using var memoryStream = new MemoryStream();
                    using var binaryWriter = new BinaryWriter(memoryStream);

                    binaryWriter.Write(broadcastKey);
                    binaryWriter.Write(broadcastVersion);
                    binaryWriter.Write(listenPort);

                    if (bytesToSend != null)
                    {
                        binaryWriter.Write(bytesToSend);
                    }

                    bytes = new byte[memoryStream.Length];
                    Array.Copy(memoryStream.GetBuffer(), bytes, bytes.Length);
                }
                
                while (true)
                {
                    udpClient.Send(bytes, bytes.Length, broadcastEndPoint);
                    Log.Debug("Broadcast message sent.");
                
                    Thread.Sleep(broadcastInterval);
                }
            }
            catch (ThreadAbortException e)
            {
                Log.Debug("Error while broadcast: {0}", e.Message);
            }
            catch (Exception e)
            {
                Log.Error("Error while broadcast: {0}", e.Message);
            }
            finally
            {
                udpClient.Close();
            }
        }

        private void SendTo(IPEndPoint point, byte[] bytes)
        {
            var udpClient = new UdpClient();

            using var memoryStream = new MemoryStream();
            using var binaryWriter = new BinaryWriter(memoryStream);
            binaryWriter.Write(broadcastKey);
            binaryWriter.Write(broadcastVersion);
            binaryWriter.Write(bytes);

            udpClient.Send(memoryStream.GetBuffer(), (int) memoryStream.Length, point);
            udpClient.Close();
        }
        
        private void ListenForBroadcast()
        {
            var udpClient = new UdpClient(broadcastPort);
            var remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

            try
            {
                while (true)
                {
                    var receivedBytes = udpClient.Receive(ref remoteEndPoint);
                    Log.Debug("Received broadcast from {0}:{1}", remoteEndPoint.Address, remoteEndPoint.Port);

                    try
                    {
                        if (onReceiveBroadcast != null)
                        {
                            var memoryStream = new MemoryStream(receivedBytes);
                            var binaryReader = new BinaryReader(memoryStream);
                            if (binaryReader.ReadInt32() != broadcastKey)
                            {
                                continue;
                            }

                            if (binaryReader.ReadInt32() != broadcastVersion)
                            {
                                continue;
                            }

                            var responsePort = binaryReader.ReadInt32();

                            var bytes = binaryReader.ReadBytes((int) memoryStream.Length - 12);

                            var networkBroadcastData = new NetworkBroadcastData();
                            networkBroadcastData.ip = remoteEndPoint.Address;
                            networkBroadcastData.port = remoteEndPoint.Port;
                            networkBroadcastData.bytes = bytes;

                            foreach (var item in onReceiveBroadcast.GetInvocationList())
                            {
                                var bytesToSend = ((Func<NetworkBroadcastData, byte[]>) item)(networkBroadcastData);

                                var point = new IPEndPoint(remoteEndPoint.Address, responsePort);
                                SendTo(point, bytesToSend);
                            }
                        }
                    }
                    catch(Exception e)
                    {
                        Log.Error("parse data error: {0}", e.Message);
                    }
                }
            }
            catch (ThreadAbortException e)
            {
                Log.Debug("Error while listening for UDP broadcasts: {0}", e.Message);
            }
            catch (Exception e)
            {
                Log.Error("Error while listening for UDP broadcasts: {0}", e.Message);
            }
            finally
            {
                udpClient.Close();
            }
        }
                
        private void ListenForResponse()
        {
            var udpClient = new UdpClient(listenPort);
            var remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

            try
            {
                while (true)
                {
                    var receivedBytes = udpClient.Receive(ref remoteEndPoint);
                    Log.Debug("Received response from {0}:{1}", remoteEndPoint.Address, remoteEndPoint.Port);

                    try
                    {
                        var memoryStream = new MemoryStream(receivedBytes);
                        var binaryReader = new BinaryReader(memoryStream);
                        if (binaryReader.ReadInt32() != broadcastKey)
                        {
                            continue;
                        }

                        if (binaryReader.ReadInt32() != broadcastVersion)
                        {
                            continue;
                        }

                        var bytes= binaryReader.ReadBytes((int) memoryStream.Length - 8);

                        if (responseDatas.Exists(data => data.ip.Equals(remoteEndPoint.Address)))
                        {
                            continue;
                        }
                
                        var networkResponseData = new NetworkResponseData();
                        networkResponseData.ip = remoteEndPoint.Address;
                        networkResponseData.port = remoteEndPoint.Port;
                        networkResponseData.bytes = bytes;
                        
                        responseDatas.Add(networkResponseData);
                    }
                    catch
                    {
                        //ignore
                    }
                }
            }
            catch (ThreadAbortException e)
            {
                Log.Debug("Error while listening for UDP response: {0}", e.Message);
            }
            catch (Exception e)
            {
                Log.Error("Error while listening for UDP response: {0}", e.Message);
            }
            finally
            {
                udpClient.Close();
            }
        }
        
        public void Close()
        {
            time = 0;
            listenPort = 0;
            responseDatas.Clear();
            onReceiveResponse = null;
            onReceiveBroadcast = null;

            if (broadcastThread != null)
            {
                broadcastThread.Abort();
                broadcastThread = null;
            }
            
            if (listenForResponseThread != null)
            {
                listenForResponseThread.Abort();
                listenForResponseThread = null;
            }

            if (listenForBroadcastThread != null)
            {
                listenForBroadcastThread.Abort();
                listenForBroadcastThread = null;
            }
        }

        protected override void OnDestroy()
        {
            Close();
            base.OnDestroy();
        }
    }
    
    public class NetworkData
    {
        public IPAddress ip;
        public int port;
        public byte[] bytes;
    }
    
    public class NetworkBroadcastData : NetworkData
    {
        
    }
    
    public class NetworkResponseData : NetworkData
    {

    }
}