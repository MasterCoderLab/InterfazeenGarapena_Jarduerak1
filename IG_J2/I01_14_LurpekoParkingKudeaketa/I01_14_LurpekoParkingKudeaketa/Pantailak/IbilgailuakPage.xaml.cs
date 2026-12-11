using I01_14_LurpekoParkingKudeaketa.Ereduak;
using I01_14_LurpekoParkingKudeaketa.Kudeaketa;
using I01_14_LurpekoParkingKudeaketa.Resources.Strings;

namespace I01_14_LurpekoParkingKudeaketa.Pantailak;

/// <summary>
/// Ibilgailuen bilaketa, fitxa eta aparkatzeen historikoa erakusten ditu.
/// Ibilgailu bakoitzaren uneko egoera eta jabearen datuak ere erakusten ditu.
/// </summary>
public partial class IbilgailuakPage : ContentPage
{
    /// <summary>Pantailaren uneko diseinua.</summary>
    private bool? _diseinuEstua;

    /// <summary>XAML osagaien hasieratze-egoera.</summary>
    private readonly bool _hasieratuta;

    /// <summary>Zerrenda eguneratzen ari den adierazten du.</summary>
    private bool _zerrendaEguneratzen;

    /// <summary>AppShell bidez aparkalekuaren kudeatzailea lortzen du.</summary>
    private ParkingKudeatzailea Kudeatzailea =>
        ((AppShell)Shell.Current).Kudeatzailea;

    /// <summary>Ibilgailuen pantailako XAML osagaiak hasieratzen ditu.</summary>
    public IbilgailuakPage()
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

        // Kontrolak prest egon eta neurriak baliodunak izan behar dira.
        if (!_hasieratuta || width <= 0 || height <= 0)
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

        // Pantaila estuetan zerrenda eta xehetasunak bertikalki kokatzen dira.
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

            Grid.SetRow(XehetasunSarea, 1);
            Grid.SetColumn(XehetasunSarea, 0);

            XehetasunSarea.RowDefinitions[0].Height =
                new GridLength(3, GridUnitType.Star);

            XehetasunSarea.RowDefinitions[1].Height =
                new GridLength(2, GridUnitType.Star);
        }
        // Pantaila zabaletan zerrenda eta xehetasunak alboz albo kokatzen dira.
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

            Grid.SetRow(XehetasunSarea, 0);
            Grid.SetColumn(XehetasunSarea, 1);

            XehetasunSarea.RowDefinitions[0].Height =
                GridLength.Auto;

            XehetasunSarea.RowDefinitions[1].Height =
                new GridLength(1, GridUnitType.Star);
        }
    }

    /// <summary>Pantaila irekitzean ibilgailuen zerrenda kargatzen du.</summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Beste pantaila batetik hautatutako ibilgailua matrikularen bidez berreskuratzen da.
        Ibilgailua? hautatua =
            Kudeatzailea.HautatutakoIbilgailua;

        IbilgailuakEguneratu(hautatua?.Matrikula);
    }

    /// <summary>Bilaketaren emaitzak eta hautatutako ibilgailua eguneratzen ditu.</summary>
    /// <param name="hautatutakoMatrikula">
    /// Berreskuratu beharreko matrikula; null bada, uneko hautapena erabiltzen du.
    /// </param>
    private void IbilgailuakEguneratu(string? hautatutakoMatrikula = null)
    {
        // Matrikula espliziturik ez badago, zerrendako uneko hautapena erabiltzen da.
        string? matrikula = hautatutakoMatrikula
            ?? (IbilgailuZerrenda.SelectedItem as Ibilgailua)?.Matrikula;

        // Eguneratzean bilaketa- eta hautapen-gertaerek beste eguneratzerik ez sortzea bermatzen da.
        _zerrendaEguneratzen = true;

        try
        {
            // Matrikula zehatza eskatu bada, bilaketa kentzen da ibilgailua aurkitu ahal izateko.
            if (hautatutakoMatrikula is not null)
            {
                Bilaketa.Text = "";
            }

            // Kudeatzaileak bilaketa aplikatzen du eta emaitzak matrikularen arabera ordenatzen dira.
            List<Ibilgailua> emaitzak = Kudeatzailea
                .IbilgailuakBilatu(Bilaketa.Text)
                .OrderBy(ibilgailua => ibilgailua.Matrikula)
                .ToList();

            // Aurreko hautapena mantentzen da eskuragarri badago; bestela, lehen emaitza hartzen da.
            Ibilgailua? hautatua = emaitzak
                .FirstOrDefault(ibilgailua =>
                    ibilgailua.Matrikula == matrikula)
                ?? emaitzak.FirstOrDefault();

            IbilgailuZerrenda.SelectedItem = null;
            IbilgailuZerrenda.ItemsSource = emaitzak;
            IbilgailuZerrenda.SelectedItem = hautatua;

            IbilgailuKopurua.Text = $"{emaitzak.Count} ibilgailu";

            XehetasunakEguneratu(hautatua);
        }
        // Eguneratze-kontrola leheneratzen da, errorea gertatu arren.
        finally
        {
            _zerrendaEguneratzen = false;
        }
    }

    /// <summary>Bilaketa-testua aldatzean ibilgailuen zerrenda eguneratzen du.</summary>
    /// <param name="sender">Gertaera sortu duen bilatzailea.</param>
    /// <param name="e">Testu-aldaketaren informazioa.</param>
    private void BilaketaAldatuta(object? sender, TextChangedEventArgs e)
    {
        // Kontrolak prest badaude eta beste eguneratzerik ez badago soilik egiten da bilaketa.
        if (_hasieratuta && !_zerrendaEguneratzen &&
            Shell.Current is not null)
        {
            IbilgailuakEguneratu();
        }
    }

    /// <summary>Zerrendan hautatutako ibilgailuaren datuak erakusten ditu.</summary>
    /// <param name="sender">Ibilgailuen zerrenda.</param>
    /// <param name="e">Hautatutako elementuaren informazioa.</param>
    private void IbilgailuaHautatua(
        object? sender, SelectionChangedEventArgs e)
    {
        // Zerrenda berritzean sortutako hautapen-gertaerak baztertzen dira.
        if (!_hasieratuta || _zerrendaEguneratzen)
        {
            return;
        }

        Ibilgailua? ibilgailua =
            e.CurrentSelection.FirstOrDefault() as Ibilgailua;

        XehetasunakEguneratu(ibilgailua);
    }

    /// <summary>Ibilgailuaren fitxa, uneko egoera eta historikoa eguneratzen ditu.</summary>
    /// <param name="ibilgailua">Hautatutako ibilgailua edo null.</param>
    private void XehetasunakEguneratu(Ibilgailua? ibilgailua)
    {
        Kudeatzailea.HautatutakoIbilgailua = ibilgailua;

        // Hautapenik gabe, fitxa ezkutatu eta historikoa hustu egiten da.
        if (ibilgailua is null)
        {
            IbilgailuHutsa.IsVisible = true;
            IbilgailuFitxaEduki.IsVisible = false;

            HistoriaZerrenda.ItemsSource = null;
            HistoriaKopurua.Text = "0 erregistro";

            return;
        }

        IbilgailuHutsa.IsVisible = false;
        IbilgailuFitxaEduki.IsVisible = true;

        IbilgailuIzenburua.Text =
            $"{ibilgailua.Marka} {ibilgailua.Modeloa}";

        IbilgailuMatrikula.Text = ibilgailua.Matrikula;
        IbilgailuMarka.Text = ibilgailua.Marka;
        IbilgailuModeloa.Text = ibilgailua.Modeloa;
        IbilgailuKolorea.Text = ibilgailua.Kolorea;
        IbilgailuMota.Text = ibilgailua.Mota.ToString();
        IbilgailuJabea.Text = ibilgailua.Jabea.IzenOsoa;

        IbilgailuElektrikoa.Text =
            ibilgailua.ElektrikoaDa ? "Bai" : "Ez";

        // Aparkatze aktiboa lehenengo kokatzen da, eta gainerakoak berrienetik zaharrenera.
        List<Aparkatzea> historia = Kudeatzailea
            .HistoriaBilatu(ibilgailua)
            .OrderByDescending(aparkatzea => aparkatzea.AktiboDa)
            .ThenByDescending(aparkatzea => aparkatzea.SarreraData)
            .ToList();

        // Amaitu gabeko aparkatzea erabiltzen da ibilgailuaren uneko egoera zehazteko.
        Aparkatzea? aktiboa = historia
            .FirstOrDefault(aparkatzea => aparkatzea.AktiboDa);

        EgoeraErakutsi(aktiboa);
        HistoriaErakutsi(historia);
    }

    /// <summary>Ibilgailuaren uneko egoera eta plaza erakusten ditu.</summary>
    /// <param name="aktiboa">Uneko aparkatzea edo null.</param>
    private void EgoeraErakutsi(Aparkatzea? aktiboa)
    {
        string koloreGakoa;

        // Aparkatze aktiboaren arabera egoera, plaza eta kolore semantikoa hautatzen dira.
        if (aktiboa is not null)
        {
            IbilgailuEgoera.Text = "Aparkatuta";
            IbilgailuPlaza.Text = $"Plaza: {aktiboa.Plaza.Zenbakia}";
            koloreGakoa = "Okupatuta";
        }
        else
        {
            IbilgailuEgoera.Text = "Aparkatu gabe";
            IbilgailuPlaza.Text = "Plaza: —";
            koloreGakoa = "Libre";
        }

        // Egoerari dagozkion gai argiko eta iluneko koloreak baliabide komunetatik lortzen dira.
        var koloreak = Application.Current!.Resources;

        Color atzekoa =
            (Color)koloreak[$"{koloreGakoa}Atzekoa"];

        Color atzekoIluna =
            (Color)koloreak[$"{koloreGakoa}AtzekoIluna"];

        Color testua =
            (Color)koloreak[$"{koloreGakoa}Testua"];

        Color testuIluna =
            (Color)koloreak[$"{koloreGakoa}TestuIluna"];

        // Koloreak kontrol guztietan aplikatzen dira, sistemaren gaiari egokitzeko.
        IbilgailuEgoeraPanela.SetAppThemeColor(
            VisualElement.BackgroundColorProperty,
            atzekoa, atzekoIluna);

        IbilgailuEgoera.SetAppThemeColor(
            Label.TextColorProperty,
            testua, testuIluna);

        IbilgailuPlaza.SetAppThemeColor(
            Label.TextColorProperty,
            testua, testuIluna);
    }

    /// <summary>Aparkatzeen historikoa taulan erakusteko prestatzen du.</summary>
    /// <param name="historia">Ibilgailuaren aparkatze-erregistroen zerrenda.</param>
    private void HistoriaErakutsi(List<Aparkatzea> historia)
    {
        // Select bidez historikoa taularako prestatzen da; amaitu gabeko egonaldietan irteera eta ordainketa bereizten dira.
        var erregistroak = historia
            .Select(aparkatzea => new
            {
                Plaza = aparkatzea.Plaza.Zenbakia,

                Sarrera = aparkatzea.SarreraData
                    .ToString("dd/MM/yyyy\nHH:mm"),

                Irteera = aparkatzea.IrteeraData
                    ?.ToString("dd/MM/yyyy\nHH:mm")
                    ?? AppResources.Active,

                Zenbatekoa = aparkatzea.OrdaindutakoZenbatekoa.HasValue
                    ? aparkatzea.OrdaindutakoZenbatekoa.Value
                        .ToString("N2") + " €"
                    : "—"
            })
            .ToList();

        HistoriaZerrenda.ItemsSource = erregistroak;
        HistoriaKopurua.Text = $"{erregistroak.Count} erregistro";
    }
}
