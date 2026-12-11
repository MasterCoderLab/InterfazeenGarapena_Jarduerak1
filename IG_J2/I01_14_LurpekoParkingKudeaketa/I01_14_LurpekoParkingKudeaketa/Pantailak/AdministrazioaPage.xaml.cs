using I01_14_LurpekoParkingKudeaketa.Ereduak;
using I01_14_LurpekoParkingKudeaketa.Kudeaketa;
using SQLite;

namespace I01_14_LurpekoParkingKudeaketa.Pantailak;

/// <summary>Plazak, bezeroak eta ibilgailuak administratzeko pantaila.</summary>
public partial class AdministrazioaPage : ContentPage
{
    /// <summary>Pantailaren uneko diseinua.</summary>
    private bool? _diseinuEstua;
    /// <summary>Hautatutako plazaren identifikatzailea.</summary>
    private string? _hautatutakoZenbakia;
    /// <summary>Hautatutako ibilgailuaren jabea.</summary>
    private Bezeroa? _hautatutakoBezeroa;
    /// <summary>Editatzeko hautatutako ibilgailuaren matrikula.</summary>
    private string? _hautatutakoMatrikula;
    /// <summary>AppShell bidez aparkalekuaren kudeatzailea lortzen du.</summary>
    private ParkingKudeatzailea Kudeatzailea => ((AppShell)Shell.Current).Kudeatzailea;

    /// <summary>Pantaila eta formularioen hasierako aukerak prestatzen ditu.</summary>
    public AdministrazioaPage()
    {
        InitializeComponent();
        IbilgailuMotaAukera.ItemsSource = Enum.GetValues<IbilgailuMota>().ToList();
        PlazaGarbitu();
        BezeroaGarbitu();
        AtalaErakutsi(true);
    }

    /// <summary>Panelak pantailaren zabalerara egokitzen ditu.</summary>
    /// <param name="width">Pantailaren zabalera erabilgarria.</param>
    /// <param name="height">Pantailaren altuera erabilgarria.</param>
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (width <= 0 || height <= 0 || PlazakSarea is null || BezeroakSarea is null)
            return;

        // Diseinua atalasea zeharkatzean soilik berrantolatzen da.
        bool estua = width < 800;
        if (_diseinuEstua == estua)
            return;
        _diseinuEstua = estua;
        PanelakKokatu(PlazakSarea, PlazaZerrendaPanela, PlazaFormularioPanela, estua);
        PanelakKokatu(BezeroakSarea, BezeroZerrendaPanela, BezeroFormularioPanela, estua);
    }

    /// <summary>Zerrenda eta formularioa alboz albo edo bata bestearen azpian kokatzen ditu.</summary>
    /// <param name="sarea">Atalaren sarea.</param>
    /// <param name="zerrenda">Zerrendaren panela.</param>
    /// <param name="formularioa">Formularioaren panela.</param>
    /// <param name="estua">Pantaila estua den.</param>
    private static void PanelakKokatu(Grid sarea, View zerrenda, View formularioa, bool estua)
    {
        sarea.RowDefinitions[0].Height = new GridLength(estua ? 2 : 1, GridUnitType.Star);
        sarea.RowDefinitions[1].Height = estua ? new GridLength(3, GridUnitType.Star) : new GridLength(0);
        Grid.SetColumnSpan(zerrenda, estua ? 2 : 1);
        Grid.SetRow(formularioa, estua ? 1 : 0);
        Grid.SetColumn(formularioa, estua ? 0 : 1);
        Grid.SetColumnSpan(formularioa, estua ? 2 : 1);
    }

    /// <summary>Pantaila irekitzean uneko datuak berreskuratzen ditu.</summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        PlazakEguneratu();
        BezeroakEguneratu();
    }

    /// <summary>Hautatutako administrazio-atala erakusten du.</summary>
    /// <param name="plazak">Egia bada, plazen atala erakusten du.</param>
    private void AtalaErakutsi(bool plazak)
    {
        PlazakSarea.IsVisible = plazak;
        BezeroakSarea.IsVisible = !plazak;
        PlazakAtalaBotoia.FontAttributes = plazak ? FontAttributes.Bold : FontAttributes.None;
        BezeroakAtalaBotoia.FontAttributes = plazak ? FontAttributes.None : FontAttributes.Bold;
        PlazakAtalaBotoia.Opacity = plazak ? 1 : 0.75;
        BezeroakAtalaBotoia.Opacity = plazak ? 0.75 : 1;
    }

    /// <summary>Plazen atala irekitzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void PlazakAtalaIreki(object? sender, EventArgs e) => AtalaErakutsi(true);

    /// <summary>Bezeroen eta ibilgailuen atala irekitzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void BezeroakAtalaIreki(object? sender, EventArgs e) => AtalaErakutsi(false);

    /// <summary>Administrazio-eragiketa exekutatu eta dagokion zerrenda berritzen du.</summary>
    /// <param name="ekintza">Exekutatu beharreko eragiketa.</param>
    /// <param name="mezua">Eragiketa zuzenaren mezua.</param>
    /// <param name="plazak">Plazen eragiketa den.</param>
    private async Task EkintzaEgin(Action ekintza, string mezua, bool plazak)
    {
        try
        {
            // Gordetzeak huts egiten badu, formularioa mantentzen da zuzentzeko.
            ekintza();
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync("Administrazioa", ex.Message, "Ados");
            return;
        }
        catch (SQLiteException)
        {
            await DisplayAlertAsync("Administrazioa", "Datu-baseko eragiketa ezin izan da osatu.", "Ados");
            return;
        }

        // Eragiketa gordetakoan zerrenda berritzen da, arrakasta-mezua erakutsi aurretik.
        if (plazak)
            PlazakEguneratu();
        else
            BezeroakEguneratu();
        await DisplayAlertAsync("Administrazioa", mezua, "Ados");
    }

    /// <summary>Plazen bilaketa aplikatu eta zerrenda eguneratzen du.</summary>
    private void PlazakEguneratu()
    {
        PlazaGarbitu();
        string testua = PlazaBilatzailea.Text?.Trim() ?? "";
        // Zenbakia, solairua eta mota bilaketa berean iragazten dira.
        var plazak = Kudeatzailea.PlazakIragazi(null, null, null, false)
            .Where(p => p.Zenbakia.Contains(testua, StringComparison.OrdinalIgnoreCase)
                || p.Solairua.ToString().Contains(testua)
                || p.MotaIzena.Contains(testua, StringComparison.OrdinalIgnoreCase)).ToList();
        PlazaZerrenda.ItemsSource = plazak;
        PlazaKopurua.Text = $"{plazak.Count} plaza";
    }

    /// <summary>Plazen bilaketa aldatzean zerrenda berritzen du.</summary>
    /// <param name="sender">Bilaketa-eremua.</param>
    /// <param name="e">Bilaketaren datuak.</param>
    private void PlazaBilaketaAldatuta(object? sender, TextChangedEventArgs e) => PlazakEguneratu();

    /// <summary>Plazen formularioa eta hautapena garbitzen ditu.</summary>
    private void PlazaGarbitu()
    {
        PlazaZerrenda.SelectedItem = null;
        _hautatutakoZenbakia = null;
        PlazaZenbakia.Text = "";
        PlazaZenbakia.IsReadOnly = false;
        Solairua.Text = "";
        PlazaMotaAukera.SelectedIndex = 0;
        PlazaEgoeraAukera.SelectedIndex = 0;
    }

    /// <summary>Plaza berri baten formularioa prestatzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void PlazaFormularioaGarbitu(object? sender, EventArgs e) => PlazaGarbitu();

    /// <summary>Hautatutako plazaren datuak formularioan kargatzen ditu.</summary>
    /// <param name="sender">Plazen zerrenda.</param>
    /// <param name="e">Hautapenaren datuak.</param>
    private void PlazaHautatua(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Plaza plaza)
            return;
        _hautatutakoZenbakia = plaza.Zenbakia;
        PlazaZenbakia.Text = plaza.Zenbakia;
        PlazaZenbakia.IsReadOnly = true;
        Solairua.Text = plaza.Solairua.ToString();
        PlazaMotaAukera.SelectedIndex = (int)plaza.Mota;
        // Picker-aren posizioa ez da egoeraren enum balioarekin nahasten.
        PlazaEgoeraAukera.SelectedIndex = plaza.Egoera switch
        {
            PlazaEgoera.Okupatuta => 1,
            PlazaEgoera.Erreserbatuta => 2,
            PlazaEgoera.MantentzeLanetan => 3,
            _ => 0
        };
    }

    /// <summary>Plazaren formularioa irakurri eta baliozkotzen du.</summary>
    /// <returns>Plazaren zenbakia, solairua, mota eta egoera.</returns>
    /// <exception cref="InvalidOperationException">Nahitaezko eremuren bat baliogabea bada.</exception>
    private (string Zenbakia, int Solairua, PlazaMota Mota, PlazaEgoera Egoera) DatuakLortu()
    {
        string zenbakia = PlazaZenbakia.Text?.Trim().ToUpperInvariant() ?? "";
        if (string.IsNullOrWhiteSpace(zenbakia) || !int.TryParse(Solairua.Text, out int solairua)
            || PlazaMotaAukera.SelectedIndex < 0 || PlazaEgoeraAukera.SelectedIndex < 0)
            throw new InvalidOperationException("Plaza, solairua, mota eta egoera bete behar dira.");
        // Picker-eko egoera dagokion enum baliora bihurtzen da.
        PlazaEgoera egoera = PlazaEgoeraAukera.SelectedIndex switch
        {
            1 => PlazaEgoera.Okupatuta,
            2 => PlazaEgoera.Erreserbatuta,
            3 => PlazaEgoera.MantentzeLanetan,
            _ => PlazaEgoera.Libre
        };
        return (zenbakia, solairua, (PlazaMota)PlazaMotaAukera.SelectedIndex, egoera);
    }

    /// <summary>Plaza berria gordetzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void PlazaGehitu(object? sender, EventArgs e) => await EkintzaEgin(() =>
    {
        var d = DatuakLortu();
        Kudeatzailea.PlazaGehitu(d.Zenbakia, d.Solairua, d.Mota, d.Egoera);
    }, "Plaza gehituta.", true);

    /// <summary>Hautatutako plaza aldatzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void PlazaAldatu(object? sender, EventArgs e) => await EkintzaEgin(() =>
    {
        var d = DatuakLortu();
        if (_hautatutakoZenbakia is null || d.Zenbakia != _hautatutakoZenbakia)
            throw new InvalidOperationException("Hautatu plaza bat. Zenbakia ezin da aldatu.");
        Kudeatzailea.PlazaAldatu(d.Zenbakia, d.Solairua, d.Mota, d.Egoera);
    }, "Plaza aldatuta.", true);

    /// <summary>Hautatutako plaza mantentze-lanetan jartzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void MantentzeraJarri(object? sender, EventArgs e) => await EkintzaEgin(() =>
        Kudeatzailea.MantentzeraJarri(_hautatutakoZenbakia
            ?? throw new InvalidOperationException("Hautatu plaza bat.")),
        "Plaza mantentze-lanetan dago.", true);

    /// <summary>Baieztapenaren ondoren hautatutako plaza ezabatzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void PlazaEzabatu(object? sender, EventArgs e)
    {
        string? zenbakia = _hautatutakoZenbakia;
        if (zenbakia is null)
        {
            await DisplayAlertAsync("Administrazioa", "Hautatu plaza bat.", "Ados");
            return;
        }
        // Baieztatutako plazaren identifikatzailea gordetzen da, hautapena aldatu arren.
        if (await DisplayAlertAsync("Administrazioa", $"{zenbakia} plaza ezabatu?", "Bai", "Ez"))
            await EkintzaEgin(() => Kudeatzailea.PlazaEzabatu(zenbakia), "Plaza ezabatuta.", true);
    }

    /// <summary>Bezero aktiboen ibilgailuak eta jabeak bilatzen ditu.</summary>
    private void BezeroakEguneratu()
    {
        BezeroaGarbitu();
        string testua = BezeroBilatzailea.Text?.Trim() ?? "";
        // Ibilgailu bakoitza jabearekin erakusten da; NANa ere bilatu daiteke.
        var ibilgailuak = Kudeatzailea.IbilgailuakBilatu(null)
            .Where(i => i.Jabea.Nan.Contains(testua, StringComparison.OrdinalIgnoreCase)
                || ParkingKudeatzailea.IbilgailuaBilaketarekinBatDator(i, testua, true))
            .OrderBy(i => i.Jabea.IzenOsoa).ThenBy(i => i.Matrikula).ToList();
        BezeroIbilgailuZerrenda.ItemsSource = ibilgailuak;
        IbilgailuKopurua.Text = $"{ibilgailuak.Count} ibilgailu";
    }

    /// <summary>Bezeroen eta ibilgailuen bilaketa eguneratzen du.</summary>
    /// <param name="sender">Bilaketa-eremua.</param>
    /// <param name="e">Bilaketaren datuak.</param>
    private void BezeroBilaketaAldatuta(object? sender, TextChangedEventArgs e) => BezeroakEguneratu();

    /// <summary>Hautatutako ibilgailua eta haren jabea formularioan kargatzen ditu.</summary>
    /// <param name="sender">Ibilgailuen zerrenda.</param>
    /// <param name="e">Hautapenaren datuak.</param>
    private void IbilgailuaHautatua(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Ibilgailua i)
            return;
        _hautatutakoBezeroa = i.Jabea;
        _hautatutakoMatrikula = i.Matrikula;
        BezeroarenDatuakErakutsi(i.Jabea);
        Matrikula.Text = i.Matrikula;
        Marka.Text = i.Marka;
        Modeloa.Text = i.Modeloa;
        Kolorea.Text = i.Kolorea;
        IbilgailuMotaAukera.SelectedItem = i.Mota;
        Elektrikoa.IsChecked = i.ElektrikoaDa;
        BotoiakEguneratu();
    }

    /// <summary>Bezeroaren datuak formularioan erakusten ditu.</summary>
    /// <param name="bezeroa">Erakutsi beharreko bezeroa.</param>
    private void BezeroarenDatuakErakutsi(Bezeroa bezeroa)
    {
        Nan.Text = bezeroa.Nan;
        BezeroIzena.Text = bezeroa.Izena;
        Abizenak.Text = bezeroa.Abizenak;
        Telefonoa.Text = bezeroa.Telefonoa;
        Emaila.Text = bezeroa.Emaila;
    }

    /// <summary>Bezero eta ibilgailu berrien formularioa prestatzen du.</summary>
    private void BezeroaGarbitu()
    {
        _hautatutakoBezeroa = null;
        Nan.Text = BezeroIzena.Text = Abizenak.Text = Telefonoa.Text = Emaila.Text = "";
        IbilgailuaGarbitu();
    }

    /// <summary>Ibilgailu berrirako eremuak garbitzen ditu, jabea aldatu gabe.</summary>
    private void IbilgailuaGarbitu()
    {
        BezeroIbilgailuZerrenda.SelectedItem = null;
        _hautatutakoMatrikula = null;
        Matrikula.Text = Marka.Text = Modeloa.Text = Kolorea.Text = "";
        IbilgailuMotaAukera.SelectedItem = IbilgailuMota.Autoa;
        Elektrikoa.IsChecked = false;
        BotoiakEguneratu();
    }

    /// <summary>Hautapenaren arabera erabilgarri dauden ekintzak ezartzen ditu.</summary>
    private void BotoiakEguneratu()
    {
        bool bezeroa = _hautatutakoBezeroa is not null;
        bool ibilgailua = _hautatutakoMatrikula is not null;
        // Gako nagusiak ez dira editatzen; alta eta aldaketa bereizten dira.
        Nan.IsReadOnly = bezeroa;
        Matrikula.IsReadOnly = ibilgailua;
        // Beste ibilgailu bat gehitzean, lehendik gordetako jabearen datuak ez dira aldatzen.
        BezeroIzena.IsReadOnly = Abizenak.IsReadOnly = Telefonoa.IsReadOnly = Emaila.IsReadOnly = bezeroa && !ibilgailua;
        BezeroIbilgailuaAldatuBotoia.IsEnabled = BezeroIbilgailuaEzabatuBotoia.IsEnabled = ibilgailua;
        FormularioModua.Text = ibilgailua ? "Hautatutako erregistroa" : bezeroa
            ? "Beste ibilgailu bat gehitu" : "Bezero eta ibilgailu berria";
    }

    /// <summary>Bezero eta ibilgailu berriaren alta prestatzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void BezeroFormularioaGarbitu(object? sender, EventArgs e) => BezeroaGarbitu();

    /// <summary>Bezeroaren formularioaren datuekin objektua sortzen du.</summary>
    /// <returns>Formularioko bezeroa.</returns>
    private Bezeroa BezeroarenDatuakLortu() => new(Nan.Text ?? "", BezeroIzena.Text ?? "",
        Abizenak.Text ?? "", Telefonoa.Text ?? "", Emaila.Text ?? "");

    /// <summary>Ibilgailuaren formularioaren datuekin objektua sortzen du.</summary>
    /// <param name="jabea">Ibilgailuaren jabea.</param>
    /// <returns>Formularioko ibilgailua.</returns>
    /// <exception cref="InvalidOperationException">Ibilgailu mota hautatu ez bada.</exception>
    private Ibilgailua IbilgailuarenDatuakLortu(Bezeroa jabea)
    {
        if (IbilgailuMotaAukera.SelectedItem is not IbilgailuMota mota)
            throw new InvalidOperationException("Ibilgailu mota hautatu behar da.");
        return new Ibilgailua(Matrikula.Text ?? "", Marka.Text ?? "", Modeloa.Text ?? "",
            Kolorea.Text ?? "", jabea, mota, Elektrikoa.IsChecked);
    }

    /// <summary>Bezero berria edo hautatutako bezeroaren ibilgailu berria erregistratzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void BezeroIbilgailuaGehitu(object? sender, EventArgs e)
    {
        // Ibilgailua hautatuta badago, alta berria prestatzen da; ez da erregistrorik gordetzen oraindik.
        if (_hautatutakoBezeroa is Bezeroa bezeroa && _hautatutakoMatrikula is not null)
        {
            if (!await DisplayAlertAsync("Administrazioa", "Beste ibilgailu bat gehitu? Gorde gabeko aldaketak baztertuko dira.", "Bai", "Ez"))
                return;
            BezeroarenDatuakErakutsi(bezeroa);
            IbilgailuaGarbitu();
            return;
        }

        // Hautatutako jabea badago, ibilgailua bakarrik txertatzen da; bestela, biak batera.
        if (_hautatutakoBezeroa is Bezeroa jabea)
            await EkintzaEgin(() => Kudeatzailea.IbilgailuaGehitu(IbilgailuarenDatuakLortu(jabea)),
                "Ibilgailua gehituta.", false);
        else
            await EkintzaEgin(() => Kudeatzailea.BezeroaEtaIbilgailuaGehitu(IbilgailuarenDatuakLortu(BezeroarenDatuakLortu())),
                "Bezeroa eta ibilgailua gehituta.", false);
    }

    /// <summary>Hautatutako bezeroaren eta ibilgailuaren datuak batera eguneratzen ditu.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void BezeroIbilgailuaAldatu(object? sender, EventArgs e) => await EkintzaEgin(() =>
    {
        if (_hautatutakoBezeroa is null || _hautatutakoMatrikula is null)
            throw new InvalidOperationException("Hautatu ibilgailu bat.");
        Kudeatzailea.BezeroaEtaIbilgailuaAldatu(IbilgailuarenDatuakLortu(BezeroarenDatuakLortu()));
    }, "Datuak aldatuta.", false);

    /// <summary>Hautatutako ibilgailuari edo bezeroari baja ematen dio.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void BezeroIbilgailuaEzabatu(object? sender, EventArgs e)
    {
        if (_hautatutakoBezeroa is not Bezeroa bezeroa || _hautatutakoMatrikula is not string matrikula)
            return;

        // Baja motaren arabera, hautatutako ibilgailua edo bezeroaren ibilgailu guztiak hartzen dira.
        string? aukera = await DisplayActionSheetAsync("Zeri eman baja?", "Utzi", null,
            "Ibilgailuari", "Bezeroari eta haren ibilgailu guztiei");
        if (aukera == "Ibilgailuari" && await DisplayAlertAsync("Administrazioa", $"{matrikula} ibilgailuari baja eman?", "Bai", "Ez"))
            await EkintzaEgin(() => Kudeatzailea.IbilgailuaEzabatu(matrikula), "Ibilgailuari baja emanda.", false);
        else if (aukera == "Bezeroari eta haren ibilgailu guztiei" && await DisplayAlertAsync("Administrazioa",
            $"{bezeroa.IzenOsoa} eta haren ibilgailu guztiei baja eman?", "Bai", "Ez"))
            await EkintzaEgin(() => Kudeatzailea.BezeroaEzabatu(bezeroa.Nan), "Bezeroari baja emanda.", false);
    }
}
