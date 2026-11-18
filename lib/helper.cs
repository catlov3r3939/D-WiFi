using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.IO;
using System;
using System.Text.Json;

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

    private static string spaceForLog() {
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
};
