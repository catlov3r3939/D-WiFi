using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System;

class Program {
    static void Main() {
        Console.WriteLine("D-WiFi at your service.");
        Console.WriteLine("Copyright (c) 2026 Ultra. All Rights Reserved.\n");

        UdpClient sock = Networking.giveRcvSock();
        IPEndPoint RemoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);

        while (Networking.isConnected()) {
            Byte[] data = sock.Receive(ref RemoteIpEndPoint);

            if (!Networking.isValidPacket(data))
                continue;

            string dataStr = Encoding.ASCII.GetString(data);

            int err = Filework.insertLog(dataStr, RemoteIpEndPoint.Address.ToString());

            Other.errorHandle(err);
        }

        Console.WriteLine("\n\nWiFi has failed. Please restart program after WiFi has been connected.\n");
    }
}