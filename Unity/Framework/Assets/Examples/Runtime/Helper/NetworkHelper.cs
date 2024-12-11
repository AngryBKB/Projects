using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;

namespace Examples
{
    public static class NetworkHelper
    {
        public static int GetUsablePort(int startPort = 40000)
        {
            var ipGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
            var tcpConnections = ipGlobalProperties.GetActiveTcpConnections();
            var tcpListeners = ipGlobalProperties.GetActiveTcpListeners();
            var udpListeners = ipGlobalProperties.GetActiveUdpListeners();
            var usedPorts = new HashSet<int>();
 
            foreach (var tcpInfo in tcpConnections)
            {
                usedPorts.Add(tcpInfo.LocalEndPoint.Port);
            }
 
            foreach (var tcpInfo in tcpListeners)
            {
                usedPorts.Add(tcpInfo.Port);
            }
            
            foreach (var udpListener in udpListeners)
            {
                usedPorts.Add(udpListener.Port);
            }
 
            for (var port = startPort; port <= ushort.MaxValue; port++)
            {
                if (!usedPorts.Contains(port))
                {
                    return port;
                }
            }
 
            throw new Exception("Could not find a usable port");
        }
    }
}