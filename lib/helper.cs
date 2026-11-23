using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.IO;
using System;
using System.Text.Json;
using System.Reflection;
using System.Text;

public class Config {
    public string ping_ip { get; set; }
    public short port { get; set; }
    public int ping_timeout { get; set; }
};

static class Networking 
{
    public static UdpClient giveRcvSock(Config config) {
        UdpClient udpClient = new UdpClient(new IPEndPoint(IPAddress.Any, config.port));

        return udpClient;
    }

    public static bool isConnected(Config config) {
        Ping pingsender = new Ping();
        PingReply reply = pingsender.Send(config.ping_ip, config.ping_timeout);

        return reply.Status == IPStatus.Success;
    }

    public static bool isValidPacket(Byte[] data) {
        if (data.Length <= 3)
            return false;

        if (!CompareByteArrays(data[0..3], new Byte[] {0x03, 0x02, 0x03})) {
            return false;
        }

        return true;
    }

    private static bool CompareByteArrays(Byte[] first, Byte[] second) {
        if (first.Length != second.Length)
            return false;

        for (int i = 0; i < first.Length; i++) {
            if (first[i] != second[i])
                return false;
        }

        return true;
    }
};

static class Filework {
    public static void writeToFile(string path, string line, string ip) {
        using (StreamWriter sw = new StreamWriter(path, append: true)) {
            DateTime currentTime = DateTime.Now;
            string formatTime = currentTime.ToString("h:mm:ss tt");
            string toWrite = $"[{formatTime}] ({ip}): {line}";

            Console.WriteLine(toWrite);
            sw.WriteLine(toWrite);
        }
    }

    public static string spaceForLog() {
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "D-WiFi");
        if (!Directory.Exists(path)) {
            Directory.CreateDirectory(path);
        }

        return path;
    }

    private static string createMonthlyFolder(DateTime time) {
        string formatTime = time.ToString("MMMM-yyyy");
        string folderLoc = spaceForLog();

        string path = Path.Combine(folderLoc, formatTime);
        

        if (Directory.Exists(path)) {
            return path;
        }

        Directory.CreateDirectory(path);
        return path;
    }

    private static string createDailyFile() {
        DateTime currentTime = DateTime.Now;
        string formatTime = currentTime.ToString("M-dd");

        string path = createMonthlyFolder(currentTime) + $"/{formatTime}.txt";

        if (!File.Exists(path)) {
            using (File.Create(path)) {}
        }

        return path;
    }

    public static int insertLog(string line, string ip) {
        string path = createDailyFile();

        if (!File.Exists(path))
            return -1;

        writeToFile(path, line, ip);

        return 0;
    }

    public static string createConfig() {
        string path = spaceForLog();

        path = Path.Combine(path, "config.json");

        if (!File.Exists(path)) {
            using (File.Create(path)) {}
        }

        return path;
    }
};

static class Other {
    public static void errorHandle(int err) {
        if (err < 0) {
            Console.WriteLine($"\n\nProgram exited with the error code {err}.\n");
            Environment.Exit(err);
        }
    }

    public static Config fileToConfig() {
        string path = Filework.createConfig();

        string allText = File.ReadAllText(path);

        if (allText.Length == 0) {
            Console.WriteLine("\n\nPlease make sure the config file is correctly formatted.\n");
            Environment.Exit(-1);
        }

        Config config = 
            JsonSerializer.Deserialize<Config>(allText);

        return config;
    }

    public static void LocalHandle(Config config)
    {
        var Config = (Config)config!;
        int socketPort = 12000;
        UdpClient LocalSock = new UdpClient(new IPEndPoint(IPAddress.Loopback, socketPort));

        UdpClient OutwardSock = new UdpClient();
        IPEndPoint endP = new IPEndPoint(IPAddress.Broadcast, Config.port);

        byte[] header = { 0x03, 0x02, 0x03 };

        while (true)
        {
            IPEndPoint ipEnd = new IPEndPoint(IPAddress.Any, 0);
            byte[] data = LocalSock.Receive(ref ipEnd);

            if (data[0] == 0x00) // SEND OUT MESSAGE
            {
                byte[] newData = new byte[data.Length - 1];
                Buffer.BlockCopy(data, 1, newData, 0, data.Length - 1);

                byte[] merged = new byte[newData.Length + header.Length];
                Buffer.BlockCopy(header, 0, merged, 0, header.Length);
                Buffer.BlockCopy(newData, 0, merged, header.Length, newData.Length);

                OutwardSock.Send(merged, merged.Length, endP);
            }

            if (data[0] == 0x01) // KILL PROGRAM
            {
                Environment.Exit(0);
            }

            if (data[0] == 0x02) // GIVE PATH TO D-WIFI DIRECTORY
            {
                string path = Filework.spaceForLog();
                byte[] toSend = Encoding.UTF8.GetBytes(path);

                LocalSock.Send(toSend, toSend.Length, ipEnd);
            }
        }
    }

    public static int handleArgs(string[] args)
    {
        if (args.Length > 0)
        {
            if (args[0] == "--version")
                Console.WriteLine($"Current version is v{Assembly.GetExecutingAssembly().GetName().Version}.");

            if (args[0] == "--config-loc")
            {
                string path = Filework.createConfig();

                Console.WriteLine($"Configuration File --> {path}");
            }

            return 1;
        } else {
            return 0;
        }
    }
};
