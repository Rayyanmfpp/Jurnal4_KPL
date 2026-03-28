public class KodePaket
{
    public Dictionary<string, string> daftarPaket = new Dictionary<string, string>()
    {
        {"basic", "P201" },
        {"standart", "P202"},
        {"premium", "P203"},
        {"unlimited", "P204" },
        {"gaming", "P205"  },
        { "streaming", "P206" },
        {"family","P207"  },
        {"business", "P208" },
        {"student", "P209" },
        {"traveler", "P210" }
    };


    public string getKodepaket(string namaPaket)
    {
        if (daftarPaket.ContainsKey(namaPaket.ToLower()))
        {
            return daftarPaket[namaPaket.ToLower()];
        }
        else
        {
            return "Kode paket tidak ditemukan.";
        }
    }
}

public class main
{
    public static void Main(string[] args)
    {
        KodePaket kodePaket = new KodePaket();
        Console.WriteLine("Masukkan nama paket:");
        string namaPaket = Console.ReadLine();
        string kode = kodePaket.getKodepaket(namaPaket);
        Console.WriteLine($"Kode paket untuk {namaPaket}: {kode}");
    }
}
