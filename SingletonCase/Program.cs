public sealed class Logger
{
    private static Logger _instance;

    private Logger() { }

    public static Logger GetInstance()
    {
        if (_instance == null)
        {
            _instance = new Logger();
        }
        return _instance;
    }

    public void Log(string user)
    {
        Console.WriteLine($"[LOG - {DateTime.Now:HH:mm:ss}]: {user} mengakses LOG");
        Console.WriteLine("--=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
        Console.WriteLine("[19:20] Febry memakan sarapannya");
        Console.WriteLine("[19.40] Rangga datang ke kosan Febry");
        Console.WriteLine("[19.52] Memulai Balapan");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Logger log1 = Logger.GetInstance();
        log1.Log("EVAN");

        Console.WriteLine("");

        Logger log2 = Logger.GetInstance();
        log2.Log("DIAS");

        if (ReferenceEquals(log1, log2))
        {
            Console.WriteLine("\nlog1 dan log2 merujuk ke Instance yang SAMA.");
        }

        Console.WriteLine("Program Selesai.");
    }
}