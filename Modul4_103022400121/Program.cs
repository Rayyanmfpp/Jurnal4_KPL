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
public class MesinKopi
{
    public enum State { OFF, STANDBY, BREWING, MAINTENANCE };
    public State currentState = State.OFF;

    public void PerubahanState(String command)
    {
        bool isValid = false;
        switch (currentState)
        {
            case State.OFF:
                if (command == "power_on")
                {
                    currentState = State.STANDBY;
                    Console.WriteLine("Mesin off menjadi Standby");
                    isValid = true;
                }
                break;
            case State.STANDBY:
                if (command == "start_brew")
                {
                    currentState = State.BREWING;
                    Console.WriteLine("Mesin standby menjadi Brewing");
                    isValid = true;
                }
                else if (command == "power_off")
                {
                    Console.WriteLine("Mesin standby menjadi Off");
                    currentState = State.OFF;
                    isValid = true;
                }
                else if (command == "start_maintenance")
                {
                    Console.WriteLine("Mesin standby berubah menjadi maintenance");
                    currentState = State.MAINTENANCE;
                    isValid = true;
                }
                break;
            case State.BREWING:
                if (command == "finish_brew")
                {
                    currentState = State.STANDBY;
                    Console.WriteLine("Mesin brewing berubah menjadi standby");
                    isValid = true;
                }
                break;
            case State.MAINTENANCE:
                if (command == "finish_maintenance")
                {
                    currentState = State.STANDBY;
                    Console.WriteLine("Mesin maintenance berubah menjadi standby");
                    isValid = true;
                }
                break;
        }
        if (!isValid)
        {
            Console.WriteLine("Perubahan state tidak valid");
        }
    }

    public class main
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("\n--- Simulasi Mesin Kopi ---");
            MesinKopi mesin = new MesinKopi();
            mesin.PerubahanState("power_on");
            mesin.PerubahanState("start_brew");
            mesin.PerubahanState("finish_brew");
            mesin.PerubahanState("start_maintenance");
            mesin.PerubahanState("finish_maintenance");
            mesin.PerubahanState("power_off");
            mesin.PerubahanState("start_brew");
        }
    }
}
