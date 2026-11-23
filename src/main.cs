using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System;
using System.Threading;

class Program {
    static void Main(string[] args) {
        if (Other.handleArgs(args) != 0)
        {
            return;
        }

        Console.WriteLine("D-WiFi at your service.");
        Console.WriteLine("Copyright (c) 2026 Ultra. All Rights Reserved.\n");

        Config config = Other.fileToConfig();

        IPAddress addr;

        if (!IPAddress.TryParse(config.ping_ip, out addr)) {
            Console.WriteLine("\n\nConfig's Ping Address area is an invalid IP. Please enter another, valid IP.\n");
            return;
        }

        UdpClient sock = Networking.giveRcvSock(config);
        IPEndPoint RemoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);

        Thread t = new Thread(() => Other.LocalHandle(config));
        t.Start();

        while (Networking.isConnected(config)) {
            Byte[] data = sock.Receive(ref RemoteIpEndPoint);

            if (!Networking.isValidPacket(data))
                continue;

            string dataStr = Encoding.ASCII.GetString(data[3..]);

            int err = Filework.insertLog(dataStr, RemoteIpEndPoint.Address.ToString());

            Other.errorHandle(err);
        }

        Console.WriteLine("\n\nWiFi has failed. Please restart program after WiFi has been connected.\n");
    }
}