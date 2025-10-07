using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

public enum Kategorija { Ēdiens, Transports, Izklaide, Skola, Citi }

public class Ienākums
{
    [JsonPropertyName("Datums")]
    public DateTime Datums { get; set; }
    [JsonPropertyName("Avots")]
    public string Avots { get; set; }
    [JsonPropertyName("Summa")]
    public decimal Summa { get; set; }
}

public class Izdevums
{
    [JsonPropertyName("Datums")]
    public DateTime Datums { get; set; }
    [JsonPropertyName("Kategorija")]
    public Kategorija Kategorija { get; set; }
    [JsonPropertyName("Summa")]
    public decimal Summa { get; set; }
    [JsonPropertyName("Piezīme")]
    public string Piezīme { get; set; }
}

public class Abonements
{
    [JsonPropertyName("Nosaukums")]
    public string Nosaukums { get; set; }
    [JsonPropertyName("MēnešaCena")]
    public decimal MēnešaCena { get; set; }
    [JsonPropertyName("SākumaDatums")]
    public DateTime SākumaDatums { get; set; }
    [JsonPropertyName("Aktīvs")]
    public bool Aktīvs { get; set; }
}

public static class Rīki
{
    public static decimal DrošaDecimālaParsēšana(string ievade)
    {
        return decimal.TryParse(ievade, out decimal rez) && rez > 0 ? rez : throw new Exception("Nederīga summa");
    }

    public static DateTime DrošaDatumaParsēšana(string ievade)
    {
        return DateTime.TryParse(ievade, out DateTime rez) ? rez : throw new Exception("Nederīgs datums");
    }

    public static string LasītTekstu()
    {
        var teksts = Console.ReadLine();
        return string.IsNullOrWhiteSpace(teksts) ? throw new Exception("Teksts nevar būt tukšs") : teksts;
    }
}

public class Programma
{
    static List<Ienākums> Ienākumi = new();
    static List<Izdevums> Izdevumi = new();
    static List<Abonements> Abonementi = new();

    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("1) Ienākumi 2) Izdevumi 3) Abonementi 4) Saraksti 5) Filtri 6) Mēneša pārskats 7) JSON 0) Iziet");
            var izvēle = Console.ReadLine();
            try
            {
                switch (izvēle)
                {
                    case "1": IenākumuPārvaldīšana(); break;
                    case "2": IzdevumuPārvaldīšana(); break;
                    case "3": AbonementuPārvaldīšana(); break;
                    case "4": ParādītSarakstus(); break;
                    case "5": Filtrēšana(); break;
                    case "6": MēnešaPārskats(); break;
                    case "7": JsonApstrāde(); break;
                    case "0": return;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Kļūda: " + e.Message);
            }
        }
    }

    static void IenākumuPārvaldīšana()
    {
        Console.WriteLine("1) Pievienot 2) Rādīt 3) Dzēst");
        var izvēle = Console.ReadLine();
        if (izvēle == "1")
        {
            Console.Write("Datums: "); var d = Rīki.DrošaDatumaParsēšana(Console.ReadLine());
            Console.Write("Avots: "); var a = Rīki.LasītTekstu();
            Console.Write("Summa: "); var s = Rīki.DrošaDecimālaParsēšana(Console.ReadLine());
            Ienākumi.Add(new Ienākums { Datums = d, Avots = a, Summa = s });
        }
        else if (izvēle == "2")
        {
            foreach (var i in Ienākumi) Console.WriteLine($"{i.Datums:d} {i.Avots} {i.Summa}€");
        }
        else if (izvēle == "3")
        {
            for (int i = 0; i < Ienākumi.Count; i++) Console.WriteLine($"{i}) {Ienākumi[i].Avots} {Ienākumi[i].Summa}€");
            var idx = int.Parse(Console.ReadLine());
            if (idx >= 0 && idx < Ienākumi.Count) Ienākumi.RemoveAt(idx);
        }
    }

    static void IzdevumuPārvaldīšana()
    {
        Console.WriteLine("1) Pievienot 2) Rādīt 3) Dzēst");
        var izvēle = Console.ReadLine();
        if (izvēle == "1")
        {
            Console.Write("Datums: "); var d = Rīki.DrošaDatumaParsēšana(Console.ReadLine());
            Console.Write("Kategorija (Ēdiens, Transports, Izklaide, Skola, Citi): ");
            var k = Enum.TryParse<Kategorija>(Console.ReadLine(), out var kat) ? kat : throw new Exception("Nederīga kategorija");
            Console.Write("Summa: "); var s = Rīki.DrošaDecimālaParsēšana(Console.ReadLine());
            Console.Write("Piezīme: "); var p = Rīki.LasītTekstu();
            Izdevumi.Add(new Izdevums { Datums = d, Kategorija = k, Summa = s, Piezīme = p });
        }
        else if (izvēle == "2")
        {
            foreach (var e in Izdevumi) Console.WriteLine($"{e.Datums:d} {e.Kategorija} {e.Summa}€ {e.Piezīme}");
        }
        else if (izvēle == "3")
        {
            for (int i = 0; i < Izdevumi.Count; i++) Console.WriteLine($"{i}) {Izdevumi[i].Kategorija} {Izdevumi[i].Summa}€");
            var idx = int.Parse(Console.ReadLine());
            if (idx >= 0 && idx < Izdevumi.Count) Izdevumi.RemoveAt(idx);
        }
    }

    static void AbonementuPārvaldīšana()
    {
        Console.WriteLine("1) Pievienot 2) Aktivizēt/Deaktivizēt 3) Dzēst");
        var izvēle = Console.ReadLine();
        if (izvēle == "1")
        {
            Console.Write("Nosaukums: "); var n = Rīki.LasītTekstu();
            Console.Write("Mēneša cena: "); var c = Rīki.DrošaDecimālaParsēšana(Console.ReadLine());
            Console.Write("Sākuma datums: "); var d = Rīki.DrošaDatumaParsēšana(Console.ReadLine());
            Abonementi.Add(new Abonements { Nosaukums = n, MēnešaCena = c, SākumaDatums = d, Aktīvs = true });
        }
        else if (izvēle == "2")
        {
            for (int i = 0; i < Abonementi.Count; i++) Console.WriteLine($"{i}) {Abonementi[i].Nosaukums} {(Abonementi[i].Aktīvs ? "Aktīvs" : "Neaktīvs")}");
            var idx = int.Parse(Console.ReadLine());
            if (idx >= 0 && idx < Abonementi.Count) Abonementi[idx].Aktīvs = !Abonementi[idx].Aktīvs;
        }
        else if (izvēle == "3")
        {
            for (int i = 0; i < Abonementi.Count; i++) Console.WriteLine($"{i}) {Abonementi[i].Nosaukums}");
            var idx = int.Parse(Console.ReadLine());
            if (idx >= 0 && idx < Abonementi.Count) Abonementi.RemoveAt(idx);
        }
    }

    static void ParādītSarakstus()
    {
        var visi = Ienākumi.Cast<object>().Concat(Izdevumi).Concat(Abonementi).ToList();
        Console.WriteLine($"Kopā ierakstu: {visi.Count}");
    }

    static void Filtrēšana()
    {
        Console.WriteLine("Filtri nav detalizēti implementēti šajā vienkāršotajā versijā.");
    }

    static void MēnešaPārskats()
    {
        Console.Write("Ievadi mēnesi (YYYY-MM): ");
        var ievade = Console.ReadLine();
        if (DateTime.TryParseExact(ievade + "-01", "yyyy-MM-dd", null, DateTimeStyles.None, out DateTime m))
        {
            var ienākumi = Ienākumi.Where(i => i.Datums.Year == m.Year && i.Datums.Month == m.Month).Sum(i => i.Summa);
            var izdevumi = Izdevumi.Where(e => e.Datums.Year == m.Year && e.Datums.Month == m.Month).Sum(e => e.Summa);
            var abon = Abonementi.Where(a => a.Aktīvs).Sum(a => a.MēnešaCena);
            Console.WriteLine($"Ienākumi: {ienākumi}€, Izdevumi: {izdevumi}€, Abonementi: {abon}€, Neto: {ienākumi - izdevumi - abon}€");
        }
    }

    static void JsonApstrāde()
    {
        Console.WriteLine("1) Eksportēt 2) Importēt");
        var izvēle = Console.ReadLine();
        if (izvēle == "1")
        {
            var objekts = new Datubāze { Ienākumi = Ienākumi, Izdevumi = Izdevumi, Abonementi = Abonementi };
            Console.WriteLine(JsonSerializer.Serialize(objekts));
        }
        else if (izvēle == "2")
        {
            Console.WriteLine("Ievadi JSON:");
            var json = Console.ReadLine();
            try
            {
                var objekts = JsonSerializer.Deserialize<Datubāze>(json);
                Ienākumi = objekts.Ienākumi;
                Izdevumi = objekts.Izdevumi;
                Abonementi = objekts.Abonementi;
            }
            catch { Console.WriteLine("Importa kļūda"); }
        }
    }
}

public class Datubāze
{
    [JsonPropertyName("Ienākumi")]
    public List<Ienākums> Ienākumi { get; set; }
    [JsonPropertyName("Izdevumi")]
    public List<Izdevums> Izdevumi { get; set; }
    [JsonPropertyName("Abonementi")]
    public List<Abonements> Abonementi { get; set; }
}
