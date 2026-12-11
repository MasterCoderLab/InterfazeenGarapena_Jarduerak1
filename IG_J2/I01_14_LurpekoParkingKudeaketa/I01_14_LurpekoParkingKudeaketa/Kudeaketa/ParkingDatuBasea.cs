using I01_14_LurpekoParkingKudeaketa.Ereduak;
using Microsoft.Maui.Storage;
using SQLite;

namespace I01_14_LurpekoParkingKudeaketa.Kudeaketa;

/// <summary>
/// Bezeroak, ibilgailuak, plazak eta aparkatzeak SQLite fitxategian gordetzen ditu.
/// Ereduak eta datu-baseko erregistroak bereizita mantentzen ditu.
/// </summary>
public class ParkingDatuBasea
{
    /// <summary>Aparkalekuko SQLite konexioa.</summary>
    private readonly SQLiteConnection _db;

    /// <summary>
    /// Aplikazioaren SQLite konexioa ireki, taulak eta indizeak sortu eta hasierako datuak prestatzen ditu.
    /// </summary>
    public ParkingDatuBasea()
    {
        string bidea = Path.Combine(FileSystem.AppDataDirectory, "parking.db3");
        _db = new SQLiteConnection(bidea);
        // Kanpo-gakoak konexio bakoitzean aktibatzen dira.
        _db.Execute("PRAGMA foreign_keys = ON");
        EskemaSortu();
        HasierakoDatuakGehitu();
    }

    /// <summary>SQLite taulak, kanpo-gakoak eta osotasun-murrizketak sortzen ditu.</summary>
    private void EskemaSortu()
    {
        _db.RunInTransaction(() =>
        {
            _db.Execute("""
                CREATE TABLE IF NOT EXISTS Bezeroak (
                    Nan TEXT NOT NULL PRIMARY KEY, Izena TEXT NOT NULL,
                    Abizenak TEXT NOT NULL, Telefonoa TEXT NOT NULL, Emaila TEXT NOT NULL,
                    Ezabatuta INTEGER NOT NULL DEFAULT 0 CHECK (Ezabatuta IN (0, 1)))
                """);
            _db.Execute("""
                CREATE TABLE IF NOT EXISTS Ibilgailuak (
                    Matrikula TEXT NOT NULL PRIMARY KEY, Marka TEXT NOT NULL,
                    Modeloa TEXT NOT NULL, Kolorea TEXT NOT NULL, JabeNan TEXT NOT NULL,
                    Mota INTEGER NOT NULL, ElektrikoaDa INTEGER NOT NULL CHECK (ElektrikoaDa IN (0, 1)),
                    Ezabatuta INTEGER NOT NULL DEFAULT 0 CHECK (Ezabatuta IN (0, 1)),
                    FOREIGN KEY (JabeNan) REFERENCES Bezeroak(Nan) ON DELETE RESTRICT ON UPDATE RESTRICT)
                """);
            _db.Execute("""
                CREATE TABLE IF NOT EXISTS Plazak (
                    Zenbakia TEXT NOT NULL PRIMARY KEY, Solairua INTEGER NOT NULL,
                    Mota INTEGER NOT NULL, Egoera INTEGER NOT NULL,
                    Ezabatuta INTEGER NOT NULL DEFAULT 0 CHECK (Ezabatuta IN (0, 1)))
                """);
            // Datak ticks gisa eta ordainketak zentimotan gordetzen dira.
            _db.Execute("""
                CREATE TABLE IF NOT EXISTS Aparkatzeak (
                    Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    Matrikula TEXT NOT NULL, PlazaZenbakia TEXT NOT NULL, SarreraData BIGINT NOT NULL,
                    IrteeraData BIGINT, OrdaindutakoZentimoak INTEGER,
                    FOREIGN KEY (Matrikula) REFERENCES Ibilgailuak(Matrikula) ON DELETE RESTRICT ON UPDATE RESTRICT,
                    FOREIGN KEY (PlazaZenbakia) REFERENCES Plazak(Zenbakia) ON DELETE RESTRICT ON UPDATE RESTRICT,
                    CHECK ((IrteeraData IS NULL AND OrdaindutakoZentimoak IS NULL)
                        OR (IrteeraData IS NOT NULL AND OrdaindutakoZentimoak IS NOT NULL
                            AND IrteeraData >= SarreraData AND OrdaindutakoZentimoak >= 0)))
                """);

            // Ibilgailu eta plaza bakoitzak gehienez aparkatze aktibo bat izan dezake.
            _db.Execute("CREATE UNIQUE INDEX IF NOT EXISTS idx_ibilgailu_aktiboa " +
                "ON Aparkatzeak (Matrikula) WHERE IrteeraData IS NULL");
            _db.Execute("CREATE UNIQUE INDEX IF NOT EXISTS idx_plaza_aktiboa " +
                "ON Aparkatzeak (PlazaZenbakia) WHERE IrteeraData IS NULL");

            // Eskema zaharra ez da automatikoki ezabatzen edo migratzen.
            if (_db.ExecuteScalar<int>("PRAGMA foreign_keys") != 1
                || _db.ExecuteScalar<int>("SELECT COUNT(*) FROM pragma_foreign_key_list('Ibilgailuak') " +
                    "WHERE [table]='Bezeroak' AND [from]='JabeNan' AND [to]='Nan'") != 1
                || _db.ExecuteScalar<int>("SELECT COUNT(*) FROM pragma_foreign_key_list('Aparkatzeak') " +
                    "WHERE ([table]='Ibilgailuak' AND [from]='Matrikula' AND [to]='Matrikula') " +
                    "OR ([table]='Plazak' AND [from]='PlazaZenbakia' AND [to]='Zenbakia')") != 2
                || _db.ExecuteScalar<int>("SELECT COUNT(*) FROM pragma_foreign_key_check") != 0)
                throw new InvalidOperationException("Datu-basearen eskema edo kanpo-gakoak ez dira zuzenak.");
        });
    }

    /// <summary>
    /// Bezeroen taula hutsik dagoenean soilik kargatzen ditu probako datu koherenteak, transakzio bakarrean.
    /// </summary>
    private void HasierakoDatuakGehitu()
    {
        // Baja logikoak ere zenbatzen dira; datuak ez dira berriro sortzen.
        if (_db.Table<BezeroErregistroa>().Count() > 0)
        {
            return;
        }

        // Lau taulak batera betetzen dira, erregistro osatugabeak saihesteko.
        var adibideak = new DatuBiltegia();
        _db.RunInTransaction(() =>
        {
            foreach (var b in adibideak.Bezeroak)
            {
                _db.Insert(new BezeroErregistroa
                {
                    Nan = b.Nan, Izena = b.Izena, Abizenak = b.Abizenak,
                    Telefonoa = b.Telefonoa, Emaila = b.Emaila
                });
            }

            foreach (var i in adibideak.Ibilgailuak)
            {
                _db.Insert(new IbilgailuErregistroa
                {
                    Matrikula = i.Matrikula, Marka = i.Marka,
                    Modeloa = i.Modeloa, Kolorea = i.Kolorea,
                    JabeNan = i.Jabea.Nan, Mota = (int)i.Mota,
                    ElektrikoaDa = i.ElektrikoaDa
                });
            }

            foreach (var p in adibideak.Plazak)
            {
                _db.Insert(new PlazaErregistroa
                {
                    Zenbakia = p.Zenbakia, Solairua = p.Solairua,
                    Mota = (int)p.Mota, Egoera = (int)p.Egoera
                });
            }

            foreach (var a in adibideak.Aparkatzeak)
            {
                _db.Insert(new AparkatzeErregistroa
                {
                    Matrikula = a.Ibilgailua.Matrikula,
                    PlazaZenbakia = a.Plaza.Zenbakia,
                    SarreraData = a.SarreraData,
                    IrteeraData = a.IrteeraData,
                    OrdaindutakoZentimoak = a.OrdaindutakoZenbatekoa.HasValue
                        ? (int)Math.Round(a.OrdaindutakoZenbatekoa.Value * 100m)
                        : null
                });
            }
        });
    }

    /// <summary>
    /// Bezeroak irakurri eta izenaren arabera ordenatzen ditu.
    /// </summary>
    /// <param name="ezabatuakEre">Egia bada, baja emandako bezeroak ere hartzen ditu.</param>
    /// <returns>Bezeroen zerrenda.</returns>
    public List<Bezeroa> BezeroakLortu(bool ezabatuakEre = false) => _db.Table<BezeroErregistroa>()
        .ToList()
        .Where(b => ezabatuakEre || !b.Ezabatuta)
        .OrderBy(b => b.Izena)
        .Select(b => new Bezeroa(b.Nan, b.Izena, b.Abizenak, b.Telefonoa, b.Emaila))
        .ToList();

    /// <summary>
    /// Ibilgailuak irakurri eta bakoitza dagokion bezeroarekin lotzen du.
    /// </summary>
    /// <param name="ezabatuakEre">Egia bada, baja emandako ibilgailuak ere hartzen ditu.</param>
    /// <returns>Matrikularen arabera ordenatutako ibilgailuak.</returns>
    public List<Ibilgailua> IbilgailuakLortu(bool ezabatuakEre = false)
    {
        // Historikorako baja emandako jabeak ere berreskuratzen ditu.
        var bezeroak = BezeroakLortu(ezabatuakEre).ToDictionary(b => b.Nan);
        return _db.Table<IbilgailuErregistroa>().ToList()
            .Where(i => ezabatuakEre || !i.Ezabatuta)
            .OrderBy(i => i.Matrikula)
            .Select(i => new Ibilgailua(i.Matrikula, i.Marka, i.Modeloa,
                i.Kolorea, bezeroak[i.JabeNan], (IbilgailuMota)i.Mota, i.ElektrikoaDa))
            .ToList();
    }

    /// <summary>
    /// Plazak irakurri eta aparkatze aktiboetako ibilgailuekin lotzen ditu.
    /// </summary>
    /// <param name="ezabatuakEre">Egia bada, logikoki ezabatutako plazak ere itzultzen ditu historikorako.</param>
    /// <returns>Zenbakiaren arabera ordenatutako plazak.</returns>
    public List<Plaza> PlazakLortu(bool ezabatuakEre = false)
    {
        var ibilgailuak = IbilgailuakLortu().ToDictionary(i => i.Matrikula);
        // Irteera-datarik gabeko erregistroek uneko okupazioa adierazten dute.
        var okupazioak = _db.Table<AparkatzeErregistroa>().ToList()
            .Where(a => a.IrteeraData is null)
            .ToDictionary(a => a.PlazaZenbakia, a => a.Matrikula);

        return _db.Table<PlazaErregistroa>().ToList()
            .Where(p => ezabatuakEre || !p.Ezabatuta)
            .OrderBy(p => p.Zenbakia)
            .Select(p => new Plaza(p.Zenbakia, p.Solairua,
                (PlazaMota)p.Mota, (PlazaEgoera)p.Egoera,
                okupazioak.TryGetValue(p.Zenbakia, out var matrikula)
                    ? ibilgailuak[matrikula] : null))
            .ToList();
    }

    /// <summary>
    /// Aparkatzeak irakurri eta ibilgailu zein plaza objektuekin lotzen ditu, ezabatutako plazen erreferentziak mantenduz.
    /// </summary>
    /// <returns>Aparkatze aktiboen eta amaitutakoen zerrenda.</returns>
    public List<Aparkatzea> AparkatzeakLortu()
    {
        // Historikoak baja emandako ibilgailuen eta plazen erreferentziak behar ditu.
        var ibilgailuak = IbilgailuakLortu(true).ToDictionary(i => i.Matrikula);
        var plazak = PlazakLortu(true).ToDictionary(p => p.Zenbakia);
        return _db.Table<AparkatzeErregistroa>().ToList()
            .Select(a => new Aparkatzea(ibilgailuak[a.Matrikula],
                plazak[a.PlazaZenbakia], a.SarreraData, a.IrteeraData,
                a.OrdaindutakoZentimoak.HasValue
                    ? a.OrdaindutakoZentimoak.Value / 100m : null))
            .ToList();
    }

    /// <summary>
    /// Matrikula bati lotutako irteera-datarik gabeko aparkatzea bilatzen du.
    /// </summary>
    /// <param name="matrikula">Kontsultatu nahi den ibilgailuaren matrikula.</param>
    /// <returns>Aparkatze aktiboa, edo null ez badago.</returns>
    public AparkatzeErregistroa? AparkatzeAktiboaLortu(string matrikula) =>
        _db.Table<AparkatzeErregistroa>().ToList()
            .FirstOrDefault(a => a.Matrikula == matrikula && a.IrteeraData is null);

    /// <summary>
    /// Sarrera eta plazaren okupazioa SQLite transakzio berean gordetzen ditu.
    /// </summary>
    /// <param name="matrikula">Sartzen den ibilgailuaren matrikula.</param>
    /// <param name="plazaZenbakia">Esleitutako plaza librearen identifikatzailea.</param>
    /// <param name="data">Sarrera-data eta ordua.</param>
    /// <exception cref="InvalidOperationException">Ibilgailuak aparkatze aktiboa badu edo plaza ez badago libre.</exception>
    public void SarreraGorde(string matrikula, string plazaZenbakia, DateTime data)
    {
        _db.RunInTransaction(() =>
        {
            // Baja emandako edo jaberik gabeko ibilgailuak ezin dira sartu.
            var ibilgailua = IbilgailuAktiboaLortu(matrikula);
            BezeroAktiboaLortu(ibilgailua.JabeNan);

            // Transakzio barruan okupazioa berriro egiaztatzen du.
            if (AparkatzeAktiboaLortu(matrikula) is not null)
                throw new InvalidOperationException("Ibilgailuak dagoeneko aparkatze aktiboa dauka.");

            var plaza = _db.Find<PlazaErregistroa>(plazaZenbakia);
            if (plaza is null || plaza.Ezabatuta || plaza.Egoera != (int)PlazaEgoera.Libre)
                throw new InvalidOperationException("Proposatutako plaza ez dago libre.");

            _db.Insert(new AparkatzeErregistroa
            {
                Matrikula = matrikula,
                PlazaZenbakia = plazaZenbakia,
                SarreraData = data
            });
            plaza.Egoera = (int)PlazaEgoera.Okupatuta;
            _db.Update(plaza);
        });
    }

    /// <summary>
    /// Irteera-data, ordainketa eta plazaren askatzea transakzio berean gordetzen ditu.
    /// </summary>
    /// <param name="matrikula">Irteten den ibilgailuaren matrikula.</param>
    /// <param name="data">Irteera-data eta ordua.</param>
    /// <param name="zenbatekoa">Ordaindutako euroak; datu-basean zentimotan gordetzen dira.</param>
    /// <exception cref="InvalidOperationException">Aparkatze aktiborik ez badago, data baliogabea bada edo plaza aurkitzen ez bada.</exception>
    public void IrteeraGorde(string matrikula, DateTime data, decimal zenbatekoa)
    {
        _db.RunInTransaction(() =>
        {
            var aktiboa = AparkatzeAktiboaLortu(matrikula)
                ?? throw new InvalidOperationException("Ibilgailuak ez dauka aparkatze aktiborik.");
            if (data < aktiboa.SarreraData)
                throw new InvalidOperationException("Irteera-data ezin da sarrera baino lehenagokoa izan.");

            // Ordainketa zentimotan gordetzen da, eta plaza transakzio berean askatzen da.
            aktiboa.IrteeraData = data;
            aktiboa.OrdaindutakoZentimoak = (int)Math.Round(zenbatekoa * 100m);
            _db.Update(aktiboa);

            var plaza = _db.Find<PlazaErregistroa>(aktiboa.PlazaZenbakia)
                ?? throw new InvalidOperationException("Plaza ez da aurkitu.");
            plaza.Egoera = (int)PlazaEgoera.Libre;
            _db.Update(plaza);
        });
    }

    /// <summary>
    /// Plaza berri bat SQLite datu-basean gordetzen du.
    /// </summary>
    /// <param name="zenbakia">Plazaren identifikatzaile bakarra.</param>
    /// <param name="solairua">Plazaren solairua.</param>
    /// <param name="mota">Plazaren mota.</param>
    /// <param name="egoera">Plazaren hasierako egoera.</param>
    /// <exception cref="InvalidOperationException">Plaza-zenbakia dagoeneko existitzen bada.</exception>
    public void PlazaGehitu(string zenbakia, int solairua, PlazaMota mota, PlazaEgoera egoera)
    {
        if (_db.Find<PlazaErregistroa>(zenbakia) is not null)
            throw new InvalidOperationException("Plaza-zenbakia dagoeneko existitzen da.");
        _db.Insert(new PlazaErregistroa
        {
            Zenbakia = zenbakia, Solairua = solairua,
            Mota = (int)mota, Egoera = (int)egoera
        });
    }

    /// <summary>
    /// Plaza baten datuak eguneratzen ditu, egoera eta mota aldatzeko okupazio-mugak egiaztatuz.
    /// </summary>
    /// <param name="zenbakia">Aldatu beharreko plazaren identifikatzailea.</param>
    /// <param name="solairua">Solairu berria.</param>
    /// <param name="mota">Plaza mota berria.</param>
    /// <param name="egoera">Egoera berria.</param>
    /// <exception cref="InvalidOperationException">Plaza ez badago, ezabatuta badago edo okupazio-arauak urratzen badira.</exception>
    public void PlazaAldatu(string zenbakia, int solairua, PlazaMota mota, PlazaEgoera egoera)
    {
        var plaza = _db.Find<PlazaErregistroa>(zenbakia)
            ?? throw new InvalidOperationException("Plaza ez da aurkitu.");
        // Okupazioa sarrera eta irteeren bidez soilik alda daiteke.
        if (plaza.Ezabatuta)
            throw new InvalidOperationException("Ezabatutako plaza ezin da aldatu.");
        if (plaza.Egoera == (int)PlazaEgoera.Okupatuta
            && (egoera != PlazaEgoera.Okupatuta || mota != (PlazaMota)plaza.Mota))
            throw new InvalidOperationException("Okupatutako plazaren egoera eta mota ezin dira aldatu.");
        if (plaza.Egoera != (int)PlazaEgoera.Okupatuta && egoera == PlazaEgoera.Okupatuta)
            throw new InvalidOperationException("Okupazioa sarrera bidez erregistratu behar da.");

        plaza.Solairua = solairua;
        plaza.Mota = (int)mota;
        plaza.Egoera = (int)egoera;
        _db.Update(plaza);
    }

    /// <summary>
    /// Plaza logikoki ezabatzen du; historikoa gordetzeko errenkada fisikoa mantentzen da.
    /// </summary>
    /// <param name="zenbakia">Ezabatu beharreko plazaren identifikatzailea.</param>
    /// <exception cref="InvalidOperationException">Plaza ez badago edo okupatuta badago.</exception>
    public void PlazaEzabatu(string zenbakia)
    {
        var plaza = _db.Find<PlazaErregistroa>(zenbakia)
            ?? throw new InvalidOperationException("Plaza ez da aurkitu.");
        if (plaza.Egoera == (int)PlazaEgoera.Okupatuta)
            throw new InvalidOperationException("Okupatutako plaza ezin da ezabatu.");
        // Errenkada mantentzen da historikoaren erreferentziak ez galtzeko.
        plaza.Ezabatuta = true;
        _db.Update(plaza);
    }
    /// <summary>Bezero aktibo baten erregistroa lortzen du.</summary>
    /// <param name="nan">Bezeroaren NANa.</param>
    /// <returns>Bezeroaren erregistroa.</returns>
    /// <exception cref="InvalidOperationException">Bezeroa ez badago edo baja emanda badago.</exception>
    private BezeroErregistroa BezeroAktiboaLortu(string nan)
    {
        var bezeroa = _db.Find<BezeroErregistroa>(nan);
        return bezeroa is not null && !bezeroa.Ezabatuta ? bezeroa
            : throw new InvalidOperationException("Bezero aktiboa ez da aurkitu.");
    }

    /// <summary>Ibilgailu aktibo baten erregistroa lortzen du.</summary>
    /// <param name="matrikula">Ibilgailuaren matrikula.</param>
    /// <returns>Ibilgailuaren erregistroa.</returns>
    /// <exception cref="InvalidOperationException">Ibilgailua ez badago edo baja emanda badago.</exception>
    private IbilgailuErregistroa IbilgailuAktiboaLortu(string matrikula)
    {
        var ibilgailua = _db.Find<IbilgailuErregistroa>(matrikula);
        return ibilgailua is not null && !ibilgailua.Ezabatuta ? ibilgailua
            : throw new InvalidOperationException("Ibilgailu aktiboa ez da aurkitu.");
    }

    /// <summary>Ibilgailu berriaren errenkada gordetzen du.</summary>
    /// <param name="ibilgailua">Gorde beharreko ibilgailua.</param>
    /// <exception cref="InvalidOperationException">Matrikula lehendik badago edo jabea aktiboa ez bada.</exception>
    private void IbilgailuaTxertatu(Ibilgailua ibilgailua)
    {
        // Baja emandako matrikulak ere ez dira berrerabiltzen, historikoa gordetzeko.
        if (_db.Find<IbilgailuErregistroa>(ibilgailua.Matrikula) is not null)
            throw new InvalidOperationException("Matrikula dagoeneko erregistratuta dago.");
        BezeroAktiboaLortu(ibilgailua.Jabea.Nan);
        _db.Insert(new IbilgailuErregistroa
        {
            Matrikula = ibilgailua.Matrikula, Marka = ibilgailua.Marka,
            Modeloa = ibilgailua.Modeloa, Kolorea = ibilgailua.Kolorea,
            JabeNan = ibilgailua.Jabea.Nan, Mota = (int)ibilgailua.Mota,
            ElektrikoaDa = ibilgailua.ElektrikoaDa
        });
    }

    /// <summary>Bezero berria eta lehen ibilgailua batera gordetzen ditu.</summary>
    /// <param name="ibilgailua">Ibilgailua eta haren jabe berria.</param>
    /// <exception cref="InvalidOperationException">NANa edo matrikula lehendik erregistratuta badago.</exception>
    public void BezeroaEtaIbilgailuaGehitu(Ibilgailua ibilgailua)
    {
        var b = ibilgailua.Jabea;
        // Bigarren txertaketak huts egiten badu, bezeroaren alta ere desegiten da.
        _db.RunInTransaction(() =>
        {
            if (_db.Find<BezeroErregistroa>(b.Nan) is not null)
                throw new InvalidOperationException("NANa dagoeneko erregistratuta dago.");
            _db.Insert(new BezeroErregistroa
            {
                Nan = b.Nan, Izena = b.Izena, Abizenak = b.Abizenak,
                Telefonoa = b.Telefonoa, Emaila = b.Emaila
            });
            IbilgailuaTxertatu(ibilgailua);
        });
    }

    /// <summary>Lehendik dagoen bezero bati beste ibilgailu bat gehitzen dio.</summary>
    /// <param name="ibilgailua">Ibilgailua eta haren jabea.</param>
    /// <exception cref="InvalidOperationException">Matrikula edo jabea baliogabea bada.</exception>
    public void IbilgailuaGehitu(Ibilgailua ibilgailua) =>
        _db.RunInTransaction(() => IbilgailuaTxertatu(ibilgailua));

    /// <summary>Bezeroaren datuak eguneratzen ditu, NANa aldatu gabe.</summary>
    /// <param name="bezeroa">Bezeroaren datu berriak.</param>
    public void BezeroaAldatu(Bezeroa bezeroa)
    {
        var b = BezeroAktiboaLortu(bezeroa.Nan);
        b.Izena = bezeroa.Izena;
        b.Abizenak = bezeroa.Abizenak;
        b.Telefonoa = bezeroa.Telefonoa;
        b.Emaila = bezeroa.Emaila;
        _db.Update(b);
    }

    /// <summary>Ibilgailuaren ezaugarriak eguneratzen ditu, matrikula eta jabea aldatu gabe.</summary>
    /// <param name="ibilgailua">Ibilgailuaren datu berriak.</param>
    /// <exception cref="InvalidOperationException">Jabea aldatu bada edo aparkatutako ibilgailuaren bateragarritasuna aldatu nahi bada.</exception>
    public void IbilgailuaAldatu(Ibilgailua ibilgailua)
    {
        var i = IbilgailuAktiboaLortu(ibilgailua.Matrikula);
        if (i.JabeNan != ibilgailua.Jabea.Nan)
            throw new InvalidOperationException("Ibilgailuaren jabea ezin da aldatu.");

        // Aparkatuta dagoen bitartean plaza-bateragarritasuna ez da aldatzen.
        if (AparkatzeAktiboaLortu(i.Matrikula) is not null
            && (i.Mota != (int)ibilgailua.Mota || i.ElektrikoaDa != ibilgailua.ElektrikoaDa))
            throw new InvalidOperationException("Aparkatutako ibilgailuaren mota ezin da aldatu.");
        i.Marka = ibilgailua.Marka;
        i.Modeloa = ibilgailua.Modeloa;
        i.Kolorea = ibilgailua.Kolorea;
        i.Mota = (int)ibilgailua.Mota;
        i.ElektrikoaDa = ibilgailua.ElektrikoaDa;
        _db.Update(i);
    }

    /// <summary>Bezeroaren eta ibilgailuaren aldaketak transakzio berean gordetzen ditu.</summary>
    /// <param name="ibilgailua">Ibilgailuaren eta jabearen datu berriak.</param>
    public void BezeroaEtaIbilgailuaAldatu(Ibilgailua ibilgailua)
    {
        // Ibilgailuaren aldaketak huts egiten badu, bezeroaren aldaketak ere desegiten dira.
        _db.RunInTransaction(() =>
        {
            BezeroaAldatu(ibilgailua.Jabea);
            IbilgailuaAldatu(ibilgailua);
        });
    }

    /// <summary>Ibilgailu bati baja logikoa ematen dio.</summary>
    /// <param name="matrikula">Ibilgailuaren matrikula.</param>
    /// <exception cref="InvalidOperationException">Ibilgailua aparkatuta badago edo jabearen azken ibilgailua bada.</exception>
    public void IbilgailuaEzabatu(string matrikula)
    {
        _db.RunInTransaction(() =>
        {
            var i = IbilgailuAktiboaLortu(matrikula);
            if (AparkatzeAktiboaLortu(matrikula) is not null)
                throw new InvalidOperationException("Aparkatutako ibilgailua ezin da ezabatu.");

            // Bezero aktiboak gutxienez ibilgailu aktibo bat izan behar du.
            if (_db.Table<IbilgailuErregistroa>().Where(v => v.JabeNan == i.JabeNan && v.Ezabatuta == false).Count() <= 1)
                throw new InvalidOperationException("Azken ibilgailua da. Bezeroari baja eman behar zaio.");
            i.Ezabatuta = true;
            _db.Update(i);
        });
    }

    /// <summary>Bezeroari eta haren ibilgailuei baja logikoa ematen die.</summary>
    /// <param name="nan">Bezeroaren NANa.</param>
    /// <exception cref="InvalidOperationException">Bezeroaren ibilgailuren bat aparkatuta badago.</exception>
    public void BezeroaEzabatu(string nan)
    {
        _db.RunInTransaction(() =>
        {
            var b = BezeroAktiboaLortu(nan);
            var ibilgailuak = _db.Table<IbilgailuErregistroa>()
                .Where(i => i.JabeNan == nan && i.Ezabatuta == false).ToList();

            // Ibilgailu guztiak egiaztatzen dira ezer aldatu aurretik.
            if (ibilgailuak.Any(i => AparkatzeAktiboaLortu(i.Matrikula) is not null))
                throw new InvalidOperationException("Bezeroaren ibilgailuren bat aparkatuta dago.");
            foreach (var i in ibilgailuak)
            {
                i.Ezabatuta = true;
                _db.Update(i);
            }
            b.Ezabatuta = true;
            _db.Update(b);
        });
    }

}

/// <summary>
/// Bezeroen SQLite taulako erregistroa. NANa da gako nagusia.
/// </summary>
[Table("Bezeroak")]
public class BezeroErregistroa
{
    /// <summary>Bezeroaren NANa.</summary>
    [PrimaryKey] public string Nan { get; set; } = "";
    /// <summary>Bezeroaren izena.</summary>
    public string Izena { get; set; } = "";
    /// <summary>Bezeroaren abizenak.</summary>
    public string Abizenak { get; set; } = "";
    /// <summary>Harremanetarako telefonoa.</summary>
    public string Telefonoa { get; set; } = "";
    /// <summary>Helbide elektronikoa.</summary>
    public string Emaila { get; set; } = "";
    /// <summary>Bezeroari baja logikoa eman zaion.</summary>
    public bool Ezabatuta { get; set; }
}

/// <summary>
/// Ibilgailuen SQLite taulako erregistroa. JabeNan eremuak bezeroaren NANa gordetzen du.
/// </summary>
[Table("Ibilgailuak")]
public class IbilgailuErregistroa
{
    /// <summary>Ibilgailuaren matrikula.</summary>
    [PrimaryKey] public string Matrikula { get; set; } = "";
    /// <summary>Ibilgailuaren marka.</summary>
    public string Marka { get; set; } = "";
    /// <summary>Ibilgailuaren modeloa.</summary>
    public string Modeloa { get; set; } = "";
    /// <summary>Ibilgailuaren kolorea.</summary>
    public string Kolorea { get; set; } = "";
    /// <summary>Jabearen NANa.</summary>
    public string JabeNan { get; set; } = "";
    /// <summary>Motaren enum balioa.</summary>
    public int Mota { get; set; }
    /// <summary>Ibilgailua elektrikoa den.</summary>
    public bool ElektrikoaDa { get; set; }
    /// <summary>Ibilgailuari baja logikoa eman zaion.</summary>
    public bool Ezabatuta { get; set; }
}

/// <summary>
/// Plazen SQLite taulako erregistroa. Ezabatuta eremuak baja logikoa adierazten du.
/// </summary>
[Table("Plazak")]
public class PlazaErregistroa
{
    /// <summary>Plazaren identifikatzailea.</summary>
    [PrimaryKey] public string Zenbakia { get; set; } = "";
    /// <summary>Plazaren solairua.</summary>
    public int Solairua { get; set; }
    /// <summary>Motaren enum balioa.</summary>
    public int Mota { get; set; }
    /// <summary>Plazaren egoeraren enum balioa.</summary>
    public int Egoera { get; set; }
    /// <summary>Baja logikoaren egoera.</summary>
    public bool Ezabatuta { get; set; }
}

/// <summary>
/// Aparkatzeen SQLite taulako erregistroa. IrteeraData hutsik dagoenean aparkatzea aktiboa da.
/// </summary>
[Table("Aparkatzeak")]
public class AparkatzeErregistroa
{
    /// <summary>Aparkatzearen identifikatzailea.</summary>
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    /// <summary>Ibilgailuaren matrikula.</summary>
    public string Matrikula { get; set; } = "";
    /// <summary>Erabilitako plazaren zenbakia.</summary>
    public string PlazaZenbakia { get; set; } = "";
    /// <summary>Sarrera-data eta ordua.</summary>
    public DateTime SarreraData { get; set; }
    /// <summary>Irteera-data eta ordua, amaitu bada.</summary>
    public DateTime? IrteeraData { get; set; }
    /// <summary>Ordaindutako zenbatekoa zentimotan; null irteerarik ez bada.</summary>
    public int? OrdaindutakoZentimoak { get; set; }
}
