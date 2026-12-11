using I01_14_LurpekoParkingKudeaketa.Ereduak;
using I01_14_LurpekoParkingKudeaketa.Kudeaketa;

namespace I01_14_LurpekoParkingKudeaketa.Pantailak;

/// <summary>
/// Bezeroen zerrenda, datu pertsonalak eta lotutako ibilgailuak
/// erakusten ditu. Bezeroak bilatzeko eta ibilgailuen
/// fitxetara nabigatzeko aukera ematen du.
/// </summary>
public partial class BezeroakPage : ContentPage
{
    /// <summary>Pantailaren uneko diseinua.</summary>
    private bool? _diseinuEstua;

    /// <summary>Bezeroen jatorrizko zerrenda.</summary>
    private List<Bezeroa> _bezeroak = new();

    /// <summary>XAML osagaien hasieratze-egoera.</summary>
    private readonly bool _hasieratuta;

    /// <summary>Aldibereko nabigazioak saihesteko kontrola.</summary>
    private bool _nabigatzen;

    /// <summary>AppShell bidez aparkalekuaren kudeatzailea lortzen du.</summary>
    private ParkingKudeatzailea Kudeatzailea =>
    ((AppShell)Shell.Current).Kudeatzailea;

    /// <summary>Bezeroen pantailako XAML osagaiak hasieratzen ditu.</summary>
    public BezeroakPage()
    {
        InitializeComponent();
        _hasieratuta = true;
    }

    /// <summary>Pantailaren zabaleraren arabera zerrenda eta xehetasunak kokatzen ditu.</summary>
    /// <param name="width">Pantailaren zabalera erabilgarria, unitate logikoetan.</param>
    /// <param name="height">Pantailaren altuera erabilgarria, unitate logikoetan.</param>
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        // Neurri baliogabeekin ez da diseinua aldatzen.
        if (width <= 0 || height <= 0)
        {
            return;
        }

        // 800 unitateko atalasea zeharkatzean soilik berrantolatzen da diseinua.
        bool estua = width < 800;

        if (_diseinuEstua == estua)
        {
            return;
        }

        _diseinuEstua = estua;

        DiseinuNagusia.Padding = new Thickness(estua ? 10 : 18);
        Izenburua.FontSize = estua ? 22 : 26;

        // Pantaila estuetan zerrenda goian eta fitxa behean kokatzen dira.
        if (estua)
        {
            EdukiSarea.ColumnDefinitions[0].Width =
                new GridLength(1, GridUnitType.Star);

            EdukiSarea.ColumnDefinitions[1].Width =
                new GridLength(0);

            EdukiSarea.RowDefinitions[0].Height =
                new GridLength(2, GridUnitType.Star);

            EdukiSarea.RowDefinitions[1].Height =
                new GridLength(3, GridUnitType.Star);

            Grid.SetRow(XehetasunPanela, 1);
            Grid.SetColumn(XehetasunPanela, 0);
        }
        // Pantaila zabaletan bi zutabe erabiltzen dira, fitxari leku gehiago emanez.
        else
        {
            EdukiSarea.ColumnDefinitions[0].Width =
                new GridLength(2, GridUnitType.Star);

            EdukiSarea.ColumnDefinitions[1].Width =
                new GridLength(3, GridUnitType.Star);

            EdukiSarea.RowDefinitions[0].Height =
                new GridLength(1, GridUnitType.Star);

            EdukiSarea.RowDefinitions[1].Height =
                new GridLength(0);

            Grid.SetRow(XehetasunPanela, 0);
            Grid.SetColumn(XehetasunPanela, 1);
        }
    }

    /// <summary>Pantaila irekitzean bezeroen zerrenda kargatzen du.</summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Kudeatzailetik uneko bezeroak lortu eta izen osoaren arabera ordenatzen dira.
        _bezeroak = Kudeatzailea.BezeroakLortu()
            .OrderBy(bezeroa => bezeroa.IzenOsoa)
            .ToList();

        BezeroakIragazi();
    }

    /// <summary>Bilaketa-testua aldatzean bezeroen zerrenda iragazten du.</summary>
    /// <param name="sender">Gertaera sortu duen bilatzailea.</param>
    /// <param name="e">Bilaketaren aurreko eta uneko testua.</param>
    private void BilaketaAldatuta(object? sender, TextChangedEventArgs e)
    {
        // XAML kontrolak prest daudenean soilik aplikatzen da bilaketa.
        if (_hasieratuta)
        {
            BezeroakIragazi();
        }
    }

    /// <summary>Bezeroak izen osoaren edo NANaren arabera iragazten ditu.</summary>
    private void BezeroakIragazi()
    {
        string testua = (BezeroBilatzailea.Text ?? "").Trim();

        string? aurrekoNan =
            (BezeroZerrenda.SelectedItem as Bezeroa)?.Nan;

        // Izen osoa edo NANa bilatzen da, maiuskulak eta minuskulak bereizi gabe.
        List<Bezeroa> emaitzak = _bezeroak
            .Where(bezeroa =>
                bezeroa.IzenOsoa.Contains(
                    testua, StringComparison.OrdinalIgnoreCase)
                ||
                bezeroa.Nan.Contains(
                    testua, StringComparison.OrdinalIgnoreCase))
            .ToList();

        BezeroZerrenda.SelectedItem = null;
        BezeroZerrenda.ItemsSource = emaitzak;

        BezeroKopurua.Text = $"{emaitzak.Count} bezero";

        // Aurreko NANa emaitzetan badago, hautapena mantentzen da; bestela, lehen bezeroa hartzen da.
        Bezeroa? hautatua = emaitzak
            .FirstOrDefault(bezeroa => bezeroa.Nan == aurrekoNan)
            ?? emaitzak.FirstOrDefault();

        // Emaitzarik ez badago, fitxa hustu egiten da; bestela, hautapena eguneratzen da.
        if (hautatua is null)
        {
            BezeroaErakutsi(null);
        }
        else
        {
            BezeroZerrenda.SelectedItem = hautatua;
        }
    }

    /// <summary>Hautatutako bezeroaren fitxa eguneratzen du.</summary>
    /// <param name="sender">Bezeroen zerrenda.</param>
    /// <param name="e">Hautapenari buruzko informazioa.</param>
    private void BezeroaHautatua(
        object? sender, SelectionChangedEventArgs e)
    {
        // Hautapenik ez badago, null bidaltzen zaio fitxa eguneratzeko metodoari.
        Bezeroa? bezeroa =
            e.CurrentSelection.FirstOrDefault() as Bezeroa;

        BezeroaErakutsi(bezeroa);
    }

    /// <summary>Hautatutako bezeroaren datuak eta ibilgailuak erakusten ditu.</summary>
    /// <param name="bezeroa">Erakutsi beharreko bezeroa, edo null hautapenik ez badago.</param>
    private void BezeroaErakutsi(Bezeroa? bezeroa)
    {
        // Hautapenik gabe, fitxa eta ibilgailuen taula ezkutatu eta aurreko zerrenda kentzen da.
        if (bezeroa is null)
        {
            BezeroHutsa.IsVisible = true;
            BezeroFitxaEduki.IsVisible = false;

            IbilgailuTaula.IsVisible = false;
            IbilgailuHutsa.IsVisible = true;
            IbilgailuHutsa.Text = "Hautatu bezero bat.";

            IbilgailuKopurua.Text = "0 ibilgailu";

            BindableLayout.SetItemsSource(IbilgailuZerrenda, null);

            return;
        }

        BezeroHutsa.IsVisible = false;
        BezeroFitxaEduki.IsVisible = true;

        BezeroIzenOsoa.Text = bezeroa.IzenOsoa;
        BezeroNan.Text = $"NAN: {bezeroa.Nan}";

        BezeroIzena.Text = bezeroa.Izena;
        BezeroAbizenak.Text = bezeroa.Abizenak;
        BezeroNanBalioa.Text = bezeroa.Nan;
        BezeroTelefonoa.Text = bezeroa.Telefonoa;
        BezeroEmaila.Text = bezeroa.Emaila;

        // Bezeroari lotutako ibilgailuak matrikularen arabera ordenatzen dira.
        List<Ibilgailua> ibilgailuak = Kudeatzailea
            .BezeroarenIbilgailuakLortu(bezeroa)
            .OrderBy(ibilgailua => ibilgailua.Matrikula)
            .ToList();

        BindableLayout.SetItemsSource(
            IbilgailuZerrenda, ibilgailuak);

        BezeroIbilgailuKopurua.Text =
            ibilgailuak.Count.ToString();

        IbilgailuKopurua.Text =
            $"{ibilgailuak.Count} ibilgailu";

        // Ibilgailurik badago taula erakusten da; bestela, mezu hutsa.
        bool badituIbilgailuak = ibilgailuak.Count > 0;

        IbilgailuTaula.IsVisible = badituIbilgailuak;
        IbilgailuHutsa.IsVisible = !badituIbilgailuak;

        IbilgailuHutsa.Text =
            "Bezeroak ez du erregistratutako ibilgailurik.";
    }

    /// <summary>Ikusi botoiaren bidez ibilgailuaren fitxa irekitzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Botoiaren gertaerari lotutako informazioa.</param>
    private async void IbilgailuaIkusi(object? sender, EventArgs e)
    {
        // Botoiaren parametroa ibilgailu bat dela egiaztatzen da nabigatu aurretik.
        if (sender is Button botoia &&
            botoia.CommandParameter is Ibilgailua ibilgailua)
        {
            await IbilgailuaIreki(ibilgailua);
        }
    }

    /// <summary>Bi aldiz sakatutako ibilgailuaren fitxa irekitzen du.</summary>
    /// <param name="sender">Sakatutako errenkadaren kontrola.</param>
    /// <param name="e">Sakatutako ibilgailuaren informazioa.</param>
    private async void IbilgailuaBiAldizSakatuta(
        object? sender, TappedEventArgs e)
    {
        // Errenkadak ibilgailu baliodun bat badu soilik irekitzen da fitxa.
        if (e.Parameter is Ibilgailua ibilgailua)
        {
            await IbilgailuaIreki(ibilgailua);
        }
    }

    /// <summary>Hautatutako ibilgailuaren fitxara nabigatzen du.</summary>
    /// <param name="ibilgailua">Ireki beharreko ibilgailua.</param>
    /// <returns>Nabigazioaren ataza asinkronoa.</returns>
    private async Task IbilgailuaIreki(Ibilgailua ibilgailua)
    {
        // Nabigazio bat martxan badago, ez da beste bat hasten.
        if (_nabigatzen)
        {
            return;
        }

        _nabigatzen = true;

        try
        {
            // Hautapena kudeatzailean gordetzen da, helmugako pantailak berreskura dezan.
            Kudeatzailea.HautatutakoIbilgailua = ibilgailua;

            await Shell.Current.GoToAsync(
                "//nagusia/ibilgailuTab/ibilgailuak");
        }
        // Nabigazioaren kontrola leheneratzen da, errorea gertatu arren.
        finally
        {
            _nabigatzen = false;
        }
    }
}
