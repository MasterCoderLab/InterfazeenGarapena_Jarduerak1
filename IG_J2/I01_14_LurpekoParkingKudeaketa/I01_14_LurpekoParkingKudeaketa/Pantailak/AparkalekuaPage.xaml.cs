using I01_14_LurpekoParkingKudeaketa.Ereduak;
using I01_14_LurpekoParkingKudeaketa.Kudeaketa;
using I01_14_LurpekoParkingKudeaketa.Resources.Strings;
using Microsoft.Maui.Storage;

namespace I01_14_LurpekoParkingKudeaketa.Pantailak;

/// <summary>
/// Aparkalekuko plazen egoera, iragazkiak eta hautatutako
/// plazaren fitxa erakusten ditu.
/// </summary>
public partial class AparkalekuaPage : ContentPage
{
    /// <summary>Iragazkien hasieratze-egoera.</summary>
    private bool _iragazkiakHasieratuta;

    /// <summary>Pantailaren uneko diseinua.</summary>
    private bool? _diseinuEstua;

    /// <summary>Une honetan hautatutako plaza.</summary>
    private Plaza? _hautatutakoPlaza;

    /// <summary>AppShell bidez aparkalekuaren kudeatzailea lortzen du.</summary>
    private ParkingKudeatzailea Kudeatzailea =>
        ((AppShell)Shell.Current).Kudeatzailea;

    /// <summary>Aparkalekuaren pantailako XAML osagaiak hasieratzen ditu.</summary>
    public AparkalekuaPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Pantaila zabaletan zerrenda eta fitxa alboz albo kokatzen ditu;
    /// pantaila estuetan, berriz, bata bestearen azpian.
    /// </summary>
    /// <param name="width">Pantailaren zabalera erabilgarria, unitate logikoetan.</param>
    /// <param name="height">Pantailaren altuera erabilgarria, unitate logikoetan.</param>
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        // Neurri baliodunak eta emaitza-sarea erabilgarri egon arte ez du diseinua aldatzen.
        if (width <= 0 || height <= 0 || EmaitzaSarea is null)
        {
            return;
        }

        bool estua = width < 800;

        // Diseinu mota aldatu ez bada, ez ditu kontrolak berrantolatzen.
        if (_diseinuEstua == estua)
        {
            return;
        }

        _diseinuEstua = estua;
        DiseinuNagusia.Padding = new Thickness(estua ? 10 : 18);
        Izenburua.FontSize = estua ? 22 : 26;

        // Pantaila estuan altuera bi panelen artean banatzen du (2:3); zabalean lehen errenkada erabiltzen du.
        EmaitzaSarea.RowDefinitions[0].Height =
            new GridLength(estua ? 2 : 1, GridUnitType.Star);

        EmaitzaSarea.RowDefinitions[1].Height = estua
            ? new GridLength(3, GridUnitType.Star)
            : new GridLength(0);

        // Panelen kokapena eta zutabe kopurua pantailaren zabalerara egokitzen ditu.
        Grid.SetColumnSpan(PlazaZerrendaPanela, estua ? 2 : 1);
        Grid.SetRow(PlazaXehetasunPanela, estua ? 1 : 0);
        Grid.SetColumn(PlazaXehetasunPanela, estua ? 0 : 1);
        Grid.SetColumnSpan(PlazaXehetasunPanela, estua ? 2 : 1);

        // Xehetasunak pantaila estuetan soilik korritu daitezke.
        PlazaXehetasunPanela.Orientation = estua ? ScrollOrientation.Vertical : ScrollOrientation.Neither;
    }

    /// <summary>
    /// Iragazkiak, plazen laburpena eta zerrenda eguneratzen ditu.
    /// Lehen aldian iragazkien aukerak sortu eta gordetako hobespenak berreskuratzen ditu.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Lehen aldian bakarrik betetzen ditu egoeren eta moten Picker-ak, aukerak ez bikoizteko.
        if (!_iragazkiakHasieratuta)
        {
            foreach (var egoera in new[]
            {
                AppResources.All, AppResources.Available,
                AppResources.Occupied, AppResources.Reserved,
                AppResources.Maintenance
            })
            {
                EgoeraIragazkia.Items.Add(egoera);
            }

            foreach (var mota in new[]
            {
                AppResources.All, AppResources.Car,
                AppResources.Motorcycle, AppResources.Accessible,
                AppResources.Electric
            })
            {
                MotaIragazkia.Items.Add(mota);
            }

            // Gordetako indizeak Picker-en muga baliodunetara egokitzen ditu.
            EgoeraIragazkia.SelectedIndex = Math.Clamp(
                Preferences.Default.Get("parking.egoera", 0), 0, 4);

            MotaIragazkia.SelectedIndex = Math.Clamp(
                Preferences.Default.Get("parking.mota", 0), 0, 4);

            LibreakBakarrik.IsToggled =
                Preferences.Default.Get("parking.libreak", false);
        }

        // Laburpena eta solairuen aukerak plaza guztiekin eguneratzen ditu, iragazkiak aplikatu gabe.
        var plazak = Kudeatzailea
            .PlazakIragazi(null, null, null, false).ToList();

        SolairuakEguneratu(plazak);
        LaburpenaEguneratu(plazak);

        _iragazkiakHasieratuta = true;

        PlazakEguneratu();
    }

    /// <summary>Aparkaleku osoko plaza kopuruak erakusten ditu, iragazkiak aplikatu gabe.</summary>
    /// <param name="plazak">Aparkalekuko plaza guztien zerrenda.</param>
    private void LaburpenaEguneratu(List<Plaza> plazak)
    {
        GuztiraKopurua.Text = $"Guztira: {plazak.Count}";

        // Count bidez egoera bakoitzeko plazak zenbatzen ditu.
        LibreKopurua.Text =
            $"{AppResources.Available}: {plazak.Count(p => p.Egoera == PlazaEgoera.Libre)}";

        OkupatutaKopurua.Text =
            $"{AppResources.Occupied}: {plazak.Count(p => p.Egoera == PlazaEgoera.Okupatuta)}";

        ErreserbatutaKopurua.Text =
            $"{AppResources.Reserved}: {plazak.Count(p => p.Egoera == PlazaEgoera.Erreserbatuta)}";

        MantentzeKopurua.Text =
            $"{AppResources.Maintenance}: {plazak.Count(p => p.Egoera == PlazaEgoera.MantentzeLanetan)}";
    }

    /// <summary>Solairuen aukerak sortzen ditu, aurreko hautapena mantenduz.</summary>
    /// <param name="plazak">Aparkalekuko plaza guztiak.</param>
    private void SolairuakEguneratu(List<Plaza> plazak)
    {
        var aukerak = new List<string> { AppResources.All };

        // Select, Distinct eta OrderByDescending bidez solairuak behin eta beheranzko ordenan lortzen ditu.
        aukerak.AddRange(plazak
            .Select(p => p.Solairua)
            .Distinct()
            .OrderByDescending(s => s)
            .Select(s => s.ToString()));

        // Aukerak berdinak badira, ez du Picker-a berreraikitzen.
        if (SolairuIragazkia.Items.SequenceEqual(aukerak))
        {
            return;
        }

        string? aurrekoa = SolairuIragazkia.SelectedItem as string;
        bool hasieratuta = _iragazkiakHasieratuta;

        // Picker-a berritzean iragazki-gertaeren prozesamendua saihesten du.
        _iragazkiakHasieratuta = false;

        SolairuIragazkia.Items.Clear();

        foreach (string aukera in aukerak)
        {
            SolairuIragazkia.Items.Add(aukera);
        }

        int gordeta = Preferences.Default.Get("parking.solairu", 0);

        // Aurreko hautapena edo gordetako indizea berreskuratzen du; bestela, Guztiak hautatzen du.
        int indizea = aurrekoa is null
            ? Math.Clamp(gordeta, 0, aukerak.Count - 1)
            : Math.Max(0, aukerak.IndexOf(aurrekoa));

        SolairuIragazkia.SelectedIndex = indizea;
        _iragazkiakHasieratuta = hasieratuta;
    }

    /// <summary>
    /// Hautatutako iragazkiak aplikatzen ditu eta plaza hautatua berreskuratzen du.
    /// Hautapena emaitzetan ez badago, lehenengo plaza hautatzen du.
    /// </summary>
    private void PlazakEguneratu()
    {
        // TryParse bidez solairua lortzen du; aukerak zenbakirik ez badu, ez du solairuz iragazten.
        int? solairua = int.TryParse(
            SolairuIragazkia.SelectedItem?.ToString(), out int balioa)
            ? balioa : null;

        // Switch adierazpenek Picker-en indizeak enum balioetara bihurtzen dituzte; Guztiak aukerak null ematen du.
        PlazaEgoera? egoera = EgoeraIragazkia.SelectedIndex switch
        {
            1 => PlazaEgoera.Libre,
            2 => PlazaEgoera.Okupatuta,
            3 => PlazaEgoera.Erreserbatuta,
            4 => PlazaEgoera.MantentzeLanetan,
            _ => null
        };

        PlazaMota? mota = MotaIragazkia.SelectedIndex switch
        {
            1 => PlazaMota.Autoa,
            2 => PlazaMota.Motorra,
            3 => PlazaMota.MugikortasunUrrikoa,
            4 => PlazaMota.Elektrikoa,
            _ => null
        };

        string? zenbakia = _hautatutakoPlaza?.Zenbakia;

        var plazak = Kudeatzailea.PlazakIragazi(
            solairua, egoera, mota, LibreakBakarrik.IsToggled);

        // FirstOrDefault bidez aurreko plaza bilatzen du; ez badago, lehen emaitza edo null hartzen du.
        Plaza? hautatua = plazak.FirstOrDefault(p => p.Zenbakia == zenbakia)
            ?? plazak.FirstOrDefault();

        // Emaitzen zerrenda, kopurua eta hautatutako plazaren fitxa eguneratzen ditu.
        PlazaZerrenda.ItemsSource = plazak;
        PlazaKopurua.Text = string.Format(AppResources.SpaceCountFormat, plazak.Count);
        PlazaZerrenda.SelectedItem = hautatua;

        XehetasunakEguneratu(hautatua);
    }

    /// <summary>Iragazkiak hasieratuta badaude, aukerak gorde eta zerrenda eguneratzen du.</summary>
    /// <param name="sender">Gertaera sortu duen kontrola.</param>
    /// <param name="e">Gertaerari lotutako informazioa.</param>
    private void IragazkiakAldatuta(object? sender, EventArgs e)
    {
        if (_iragazkiakHasieratuta)
        {
            IragazkiakGorde();
            PlazakEguneratu();
        }
    }

    /// <summary>Plaza libreen iragazkia aldatzean zerrenda eguneratzen du.</summary>
    /// <param name="sender">Gertaera sortu duen etengailua.</param>
    /// <param name="e">Etengailuaren egoera berria.</param>
    private void LibreakBakarrikAldatuta(object? sender, ToggledEventArgs e)
    {
        IragazkiakAldatuta(sender, e);
    }

    /// <summary>Iragazkiak gailuko hobespenetan gordetzen ditu.</summary>
    private void IragazkiakGorde()
    {
        Preferences.Default.Set("parking.solairu", SolairuIragazkia.SelectedIndex);
        Preferences.Default.Set("parking.egoera", EgoeraIragazkia.SelectedIndex);
        Preferences.Default.Set("parking.mota", MotaIragazkia.SelectedIndex);
        Preferences.Default.Set("parking.libreak", LibreakBakarrik.IsToggled);
    }

    /// <summary>Hautatutako plaza lortzen du, haren fitxa eguneratzeko.</summary>
    /// <param name="sender">Plazen zerrenda.</param>
    /// <param name="e">Hautatutako plazaren informazioa.</param>
    private void PlazaHautatua(object? sender, SelectionChangedEventArgs e)
    {
        XehetasunakEguneratu(e.CurrentSelection.FirstOrDefault() as Plaza);
    }

    /// <summary>
    /// Hautatutako plazaren eta ibilgailuaren datuak erakusten ditu.
    /// BindingContext eta IsVisible bidez fitxak edo informazio-mezuak egokitzen ditu.
    /// </summary>
    /// <param name="plaza">Hautatutako plaza edo null.</param>
    private void XehetasunakEguneratu(Plaza? plaza)
    {
        _hautatutakoPlaza = plaza;

        // Plaza hautatua fitxarekin lotzen du, edo hautapena eskatzeko mezua erakusten du.
        PlazaFitxaEduki.BindingContext = plaza;
        PlazaFitxaEduki.IsVisible = plaza is not null;
        PlazaHutsa.IsVisible = plaza is null;

        // Plazan ibilgailurik badago, haren fitxa erakusten du; bestela, mezua.
        Ibilgailua? ibilgailua = plaza?.Ibilgailua;

        IbilgailuFitxaEduki.BindingContext = ibilgailua;
        IbilgailuFitxaEduki.IsVisible = ibilgailua is not null;
        IbilgailuHutsa.IsVisible = ibilgailua is null;

        // Plaza hautatu gabe dagoen eta hautatutako plazan ibilgailurik ez dagoen bereizten du.
        IbilgailuHutsa.Text = plaza is null
            ? AppResources.SelectSpace
            : AppResources.NoVehicleInSpace;
    }

    /// <summary>Plazan ibilgailurik badago, haren fitxa irekitzen du.</summary>
    /// <param name="sender">Sakatutako botoia.</param>
    /// <param name="e">Gertaerari lotutako informazioa.</param>
    private async void IbilgailuaIkusi(object? sender, EventArgs e)
    {
        if (_hautatutakoPlaza?.Ibilgailua is null)
        {
            return;
        }

        // Ibilgailua kudeatzailean hautatzen du, dagokion fitxa nabigatzean irekitzeko.
        Kudeatzailea.HautatutakoIbilgailua = _hautatutakoPlaza.Ibilgailua;
        await Shell.Current.GoToAsync("//nagusia/ibilgailuTab/ibilgailuak");
    }
}
