using I01_14_LurpekoParkingKudeaketa.Ereduak;

namespace I01_14_LurpekoParkingKudeaketa.Kudeaketa;

/// <summary>SQLite datu-basea lehen aldiz betetzeko adibide-datuak prestatzen ditu.</summary>
public class DatuBiltegia
{
    /// <summary>Hasierako bezeroak.</summary>
    public IReadOnlyList<Bezeroa> Bezeroak { get; }
    /// <summary>Hasierako ibilgailuak.</summary>
    public IReadOnlyList<Ibilgailua> Ibilgailuak { get; }
    /// <summary>Hasierako plazak.</summary>
    public IReadOnlyList<Plaza> Plazak { get; }
    /// <summary>Hasierako aparkatze aktiboak eta amaitutakoak.</summary>
    public IReadOnlyList<Aparkatzea> Aparkatzeak { get; }

    /// <summary>Elkarren artean koherenteak diren adibide-datuak sortzen ditu.</summary>
    public DatuBiltegia()
    {
        var izenak = new (string Izena, string Abizenak)[]
        {
            ("Ane", "Etxeberria"), ("Jon", "Aranburu"),
            ("Maite", "Zubizarreta"), ("Unai", "Agirre"),
            ("Leire", "Mendizabal"), ("Mikel", "Urresti"),
            ("Nerea", "Goikoetxea"), ("Iker", "Otaegi"),
            ("June", "Arregi"), ("Aitor", "Lasa"),
            ("Irati", "Garcia"), ("Asier", "Urrutia"),
            ("Miren", "Aldaz"), ("Gorka", "Elosegi"),
            ("Olatz", "Sarasola"), ("Ander", "Lertxundi"),
            ("Amaia", "Zabala"), ("Eneko", "Imaz"),
            ("Uxue", "Arozena"), ("Xabier", "Alonso"),
            ("Nahia", "Eguren")
        };
        const string nanLetrak = "TRWAGMYFPDXBNJZSQVHLCKE";

        // NANaren kontrol-letra 23ko hondarraren bidez lortzen da.
        // Bezero bakoitzari telefono eta helbide elektroniko desberdinak esleitzen zaizkio.
        Bezeroak = izenak.Select((b, i) => new Bezeroa(
            $"{i:D8}{nanLetrak[i % 23]}", b.Izena, b.Abizenak,
            $"{600000001 + i}", $"{b.Izena.ToLowerInvariant()}@example.com"))
            .ToList();

        // Bezero guztiak gutxienez ibilgailu batekin lotzen dira;
        // hiru bezerok bi ibilgailu dituzte.
        Ibilgailuak = new List<Ibilgailua>
        {
            new("1234ABC", "SEAT", "León", "Gorria", Bezeroak[0], IbilgailuMota.Autoa, false),
            new("5678DEF", "Tesla", "Model 3", "Zuria", Bezeroak[1], IbilgailuMota.Autoa, true),
            new("2222GHI", "Honda", "CB500", "Beltza", Bezeroak[0], IbilgailuMota.Motorra, false),
            new("4444JKL", "Renault", "Zoe", "Urdina", Bezeroak[2], IbilgailuMota.Autoa, true),
            new("3456MNP", "Volkswagen", "Golf", "Grisa", Bezeroak[3], IbilgailuMota.Autoa, false),
            new("6789RST", "Toyota", "Corolla", "Zuria", Bezeroak[4], IbilgailuMota.Autoa, false),
            new("2345VWX", "Yamaha", "MT-07", "Beltza", Bezeroak[5], IbilgailuMota.Motorra, false),
            new("7890BCD", "Nissan", "Leaf", "Urdina", Bezeroak[6], IbilgailuMota.Autoa, true),
            new("1001BBB", "Audi", "A5", "Beltza", Bezeroak[7], IbilgailuMota.Autoa, false),
            new("1002BBC", "Hyundai", "Ioniq 5", "Grisa", Bezeroak[8], IbilgailuMota.Autoa, true),
            new("1003BBD", "Kawasaki", "Z650", "Berdea", Bezeroak[9], IbilgailuMota.Motorra, false),
            new("1004BBF", "Ford", "Focus", "Urdina", Bezeroak[10], IbilgailuMota.Autoa, false),
            new("1005BBG", "Kia", "EV6", "Zuria", Bezeroak[11], IbilgailuMota.Autoa, true),
            new("1006BBH", "BMW", "320d", "Beltza", Bezeroak[12], IbilgailuMota.Autoa, false),
            new("1007BBJ", "Suzuki", "SV650", "Gorria", Bezeroak[13], IbilgailuMota.Motorra, false),
            new("1008BBK", "Peugeot", "208", "Zuria", Bezeroak[14], IbilgailuMota.Autoa, false),
            new("1009BBL", "Fiat", "500e", "Berdea", Bezeroak[15], IbilgailuMota.Autoa, true),
            new("1010BBM", "Dacia", "Sandero", "Grisa", Bezeroak[16], IbilgailuMota.Autoa, false),
            new("1011BBN", "Ducati", "Monster", "Gorria", Bezeroak[17], IbilgailuMota.Motorra, false),
            new("1012BBP", "Skoda", "Octavia", "Zuria", Bezeroak[18], IbilgailuMota.Autoa, false),
            new("1013BBR", "Cupra", "Born", "Urdina", Bezeroak[19], IbilgailuMota.Autoa, true),
            new("1014BBS", "Opel", "Corsa", "Grisa", Bezeroak[20], IbilgailuMota.Autoa, false),
            new("1015BBT", "Vespa", "Primavera", "Zuria", Bezeroak[7], IbilgailuMota.Motorra, false),
            new("1016BBV", "MG", "MG4", "Gorria", Bezeroak[14], IbilgailuMota.Autoa, true)
        };
        var ibilgailuak = Ibilgailuak.ToDictionary(i => i.Matrikula);

        // Bi solairuetan plaza mota eta egoera guztiak daude.
        // Okupatutako plazek ibilgailu bateragarria dute esleituta.
        Plazak = new List<Plaza>
        {
            new("P01", -1, PlazaMota.Autoa, PlazaEgoera.Okupatuta, ibilgailuak["1234ABC"]),
            new("P02", -1, PlazaMota.Autoa, PlazaEgoera.Libre),
            new("P03", -1, PlazaMota.Elektrikoa, PlazaEgoera.Okupatuta, ibilgailuak["5678DEF"]),
            new("P04", -1, PlazaMota.Motorra, PlazaEgoera.Libre),
            new("P05", -1, PlazaMota.MugikortasunUrrikoa, PlazaEgoera.Libre),
            new("P06", -1, PlazaMota.Autoa, PlazaEgoera.MantentzeLanetan),
            new("P07", -2, PlazaMota.Autoa, PlazaEgoera.Erreserbatuta),
            new("P08", -2, PlazaMota.Elektrikoa, PlazaEgoera.Libre),
            new("P09", -2, PlazaMota.Motorra, PlazaEgoera.Okupatuta, ibilgailuak["2222GHI"]),
            new("P10", -2, PlazaMota.Autoa, PlazaEgoera.Libre),
            new("P11", -2, PlazaMota.Autoa, PlazaEgoera.Libre),
            new("P12", -2, PlazaMota.Elektrikoa, PlazaEgoera.Libre),
            new("P13", -1, PlazaMota.Autoa, PlazaEgoera.Okupatuta, ibilgailuak["1001BBB"]),
            new("P14", -1, PlazaMota.Autoa, PlazaEgoera.Libre),
            new("P15", -1, PlazaMota.Elektrikoa, PlazaEgoera.Okupatuta, ibilgailuak["1002BBC"]),
            new("P16", -1, PlazaMota.Elektrikoa, PlazaEgoera.Libre),
            new("P17", -1, PlazaMota.Motorra, PlazaEgoera.Okupatuta, ibilgailuak["1003BBD"]),
            new("P18", -1, PlazaMota.Motorra, PlazaEgoera.Libre),
            new("P19", -1, PlazaMota.MugikortasunUrrikoa, PlazaEgoera.Okupatuta, ibilgailuak["1004BBF"]),
            new("P20", -1, PlazaMota.MugikortasunUrrikoa, PlazaEgoera.Erreserbatuta),
            new("P21", -1, PlazaMota.Elektrikoa, PlazaEgoera.MantentzeLanetan),
            new("P22", -1, PlazaMota.Autoa, PlazaEgoera.Libre),
            new("P23", -1, PlazaMota.MugikortasunUrrikoa, PlazaEgoera.Libre),
            new("P24", -1, PlazaMota.Autoa, PlazaEgoera.Libre),
            new("P25", -2, PlazaMota.Autoa, PlazaEgoera.Okupatuta, ibilgailuak["1005BBG"]),
            new("P26", -2, PlazaMota.Autoa, PlazaEgoera.Libre),
            new("P27", -2, PlazaMota.Elektrikoa, PlazaEgoera.Libre),
            new("P28", -2, PlazaMota.Motorra, PlazaEgoera.Libre),
            new("P29", -2, PlazaMota.Autoa, PlazaEgoera.Okupatuta, ibilgailuak["1006BBH"]),
            new("P30", -2, PlazaMota.MugikortasunUrrikoa, PlazaEgoera.Libre),
            new("P31", -2, PlazaMota.Motorra, PlazaEgoera.Libre),
            new("P32", -2, PlazaMota.Elektrikoa, PlazaEgoera.Erreserbatuta),
            new("P33", -2, PlazaMota.Motorra, PlazaEgoera.MantentzeLanetan),
            new("P34", -2, PlazaMota.Autoa, PlazaEgoera.Libre),
            new("P35", -2, PlazaMota.Elektrikoa, PlazaEgoera.Libre),
            new("P36", -2, PlazaMota.Autoa, PlazaEgoera.Libre)
        };
        var plazak = Plazak.ToDictionary(p => p.Zenbakia);
        var orain = DateTime.Now;
        var gaur = orain.Date;
        var iraupenak = new[] { 120, 60, 40, 15, 180, 90, 300, 1500, 30 };

        // Plaza okupatu bakoitzetik aparkatze aktibo bakarra sortzen da;
        // iraupen desberdinek ordu eta egun bateko baino gehiagoko egonaldiak probatzen dituzte.
        var aparkatzeak = Plazak.Where(p => p.Egoera == PlazaEgoera.Okupatuta)
            .Select((p, i) => new Aparkatzea(p.Ibilgailua!, p, orain.AddMinutes(-iraupenak[i])))
            .ToList();

        // Amaitutako egonaldiek historiko errepikatuak, gutxieneko tarifa,
        // zentimoen biribiltzea eta egun bat baino gehiagoko egonaldiak jasotzen dituzte.
        aparkatzeak.AddRange(new Aparkatzea[]
        {
            new(ibilgailuak["1234ABC"], plazak["P10"], gaur.AddDays(-8).AddHours(9), gaur.AddDays(-8).AddHours(12), 5.40m),
            new(ibilgailuak["1234ABC"], plazak["P02"], gaur.AddDays(-6).AddHours(15), gaur.AddDays(-6).AddHours(15.5), 0.90m),
            new(ibilgailuak["1234ABC"], plazak["P11"], gaur.AddDays(-3).AddHours(8), gaur.AddDays(-3).AddHours(8).AddSeconds(30), 0.03m),
            new(ibilgailuak["5678DEF"], plazak["P08"], gaur.AddDays(-6).AddHours(10), gaur.AddDays(-6).AddHours(11), 1.80m),
            new(ibilgailuak["5678DEF"], plazak["P12"], gaur.AddDays(-4).AddHours(9), gaur.AddDays(-4).AddHours(11.25), 4.05m),
            new(ibilgailuak["4444JKL"], plazak["P08"], gaur.AddDays(-4).AddHours(14), gaur.AddDays(-4).AddHours(16), 3.60m),
            new(ibilgailuak["4444JKL"], plazak["P12"], gaur.AddDays(-2).AddHours(8), gaur.AddDays(-1).AddHours(9), 45.00m),
            new(ibilgailuak["2222GHI"], plazak["P04"], gaur.AddDays(-5).AddHours(10), gaur.AddDays(-5).AddHours(10).AddMinutes(17).AddSeconds(30), 0.53m),
            new(ibilgailuak["1008BBK"], plazak["P05"], gaur.AddDays(-2).AddHours(12), gaur.AddDays(-2).AddHours(14), 3.60m)
        });
        Aparkatzeak = aparkatzeak;
    }
}