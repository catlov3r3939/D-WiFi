using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.IO;
using System;

static class Networking 
{
    public static UdpClient giveRcvSock() {
        UdpClient udpClient = new UdpClient(new IPEndPoint(IPAddress.Any, 4500));

        return udpClient;
    }

    public static bool isConnected() {
        Ping pingsender = new Ping();
        PingReply reply = pingsender.Send("1.1.1.1", 2000);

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
};

static class Other {
    public static void errorHandle(int err) {
        if (err < 0) {
            Console.WriteLine($"\n\nProgram exited with the error code {err}.\n");
            Environment.Exit(err);
        }
    }
};
