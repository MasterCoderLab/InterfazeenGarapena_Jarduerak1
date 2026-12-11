using I01_14_LurpekoParkingKudeaketa.Ereduak;
using I01_14_LurpekoParkingKudeaketa.Kudeaketa;
using System.Globalization;

namespace I01_14_LurpekoParkingKudeaketa.Pantailak;

/// <summary>Ibilgailuen sarrerak, irteerak eta ordainketak kudeatzeko interfazea.</summary>
public partial class SarreraIrteeraPage : ContentPage
{
    /// <summary>Panel bakoitzaren gutxieneko altuera leiho txikietan, unitate logikoetan.</summary>
    private const double PanelAltuera = 460;

    /// <summary>Pantailaren uneko diseinua.</summary>
    private bool? _diseinuEstua;

    /// <summary>Baieztatzeko zain dagoen plaza.</summary>
    private string? _proposatutakoPlaza;

    /// <summary>Plaza-proposamenari dagokion matrikula.</summary>
    private string? _proposatutakoMatrikula;

    /// <summary>Irteera baieztatzeko zain dagoen matrikula.</summary>
    private string? _irteerarakoMatrikula;

    /// <summary>Azken kontsultan lortutako aparkatu gabeko ibilgailuak.</summary>
    private IReadOnlyList<Ibilgailua> _sarrerakoak = Array.Empty<Ibilgailua>();

    /// <summary>Azken kontsultan lortutako aparkatze aktiboak.</summary>
    private IReadOnlyList<Aparkatzea> _irteerakoak = Array.Empty<Aparkatzea>();

    /// <summary>AppShell bidez aparkalekuaren kudeatzaile partekatua lortzen du.</summary>
    private ParkingKudeatzailea Kudeatzailea =>
        ((AppShell)Shell.Current).Kudeatzailea;

    /// <summary>XAML osagaiak hasieratzen ditu eta uneko tarifa erakusten du.</summary>
    public SarreraIrteeraPage()
    {
        InitializeComponent();
        TarifaTestua.Text = $"Tarifa: {ParkingKudeatzailea.OrdukoTarifa.ToString("N2", CultureInfo.GetCultureInfo("eu-ES"))} €/ordu. Minutuen arabera kalkulatzen da.";
    }

    /// <summary>
    /// Leihoaren tamainara egokitzen ditu panelak. Pantaila zabaletan alboz albo
    /// kokatzen dira; espazio nahikorik ez badago, korritzea gaitzen du.
    /// </summary>
    /// <param name="sender">Formularioaren edukiontzia.</param>
    /// <param name="e">Tamaina-aldaketaren gertaera.</param>
    private void FormularioarenTamainaAldatuta(object? sender, EventArgs e)
    {
        // Kontrolak sortu eta neurri erabilgarriak lortu arte ez du diseinua aldatzen.
        if (FormularioSarea is null || FormularioKorritzea is null ||
            SarreraPanela is null || IrteeraPanela is null ||
            FormularioEdukiontzia.Width <= 0 || FormularioEdukiontzia.Height <= 0 || Width <= 0)
        {
            return;
        }

        bool estua = Width < 800;

        // Zabalera-tartea aldatzen denean soilik berrantolatzen ditu panelak.
        if (_diseinuEstua != estua)
        {
            _diseinuEstua = estua;
            FormularioSarea.RowDefinitions[1].Height = estua
                ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
            Grid.SetRow(IrteeraPanela, estua ? 1 : 0);
            Grid.SetColumn(IrteeraPanela, estua ? 0 : 1);
            Grid.SetColumnSpan(IrteeraPanela, estua ? 2 : 1);
            Grid.SetColumnSpan(SarreraPanela, estua ? 2 : 1);
        }

        // Panelen antolaketaren arabera behar den altuera kalkulatzen du.
        double gutxienekoAltuera = estua ? PanelAltuera * 2 + FormularioSarea.RowSpacing : PanelAltuera;
        bool korritu = FormularioEdukiontzia.Height < gutxienekoAltuera;

        // Leiho txikietan soilik sartzen du sarea ScrollView barruan.
        // Horrela, ohiko diseinuan zerrendek beren korritze-eremua dute.
        if (korritu && FormularioKorritzea.Content is null)
        {
            FormularioEdukiontzia.Children.Remove(FormularioSarea);
            FormularioSarea.HeightRequest = gutxienekoAltuera;
            FormularioKorritzea.Content = FormularioSarea;
            FormularioKorritzea.IsVisible = true;
        }
        // Altuera nahikoa berreskuratzean, sarea jatorrizko edukiontzira itzultzen du.
        else if (!korritu && FormularioKorritzea.Content is not null)
        {
            FormularioKorritzea.Content = null;
            FormularioKorritzea.IsVisible = false;
            FormularioSarea.HeightRequest = -1;
            FormularioEdukiontzia.Children.Add(FormularioSarea);
        }
        // Sarea dagoeneko korritze-eremuan badago, altuera soilik eguneratzen du.
        else if (korritu)
        {
            FormularioSarea.HeightRequest = gutxienekoAltuera;
        }
    }

    /// <summary>Pantaila irekitzean uneko ibilgailuak eta aparkatzeak kontsultatzen ditu.</summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        ZerrendakEguneratu();
    }

    /// <summary>Bi zerrendak berritzen ditu kudeatzailearen datuekin eta aurreko kalkuluak baliogabetzen ditu.</summary>
    private void ZerrendakEguneratu()
    {
        // Beste pantaila batek edo aurreko eragiketak datuak alda ditzake.
        (_sarrerakoak, _irteerakoak) = Kudeatzailea.SarreraIrteerakoZerrendakLortu();
        // Aurreko hautapenak eta baieztatu gabeko eragiketak baliogabetzen ditu.
        SarreraZerrenda.SelectedItem = null;
        IrteeraZerrenda.SelectedItem = null;
        SarreraGarbitu();
        IrteeraGarbitu();
        SarreraIragazi();
        IrteeraIragazi();
    }

    /// <summary>Bilaketaren arabera sarrerako ibilgailuak erakusten ditu.</summary>
    private void SarreraIragazi()
    {
        string bilaketa = SarreraBilatzailea.Text?.Trim() ?? "";
        // Where bidez matrikula, marka, modeloa edo jabea bilatzen du, datu-basea berriro irakurri gabe.
        var emaitzak = _sarrerakoak
            .Where(i => ParkingKudeatzailea.IbilgailuaBilaketarekinBatDator(i, bilaketa, modeloaBarne: true)).ToList();
        SarreraZerrenda.ItemsSource = emaitzak;
        SarreraKopurua.Text = $"{emaitzak.Count} ibilgailu";
    }

    /// <summary>Irteerako ibilgailuak ibilgailuaren datuen edo plazaren arabera iragazten ditu.</summary>
    private void IrteeraIragazi()
    {
        string bilaketa = IrteeraBilatzailea.Text?.Trim() ?? "";
        // Where bidez ibilgailuaren datuekin edo plazaren zenbakiarekin bat datozen aparkatzeak hautatzen ditu.
        var emaitzak = _irteerakoak
            .Where(a => ParkingKudeatzailea.IbilgailuaBilaketarekinBatDator(a.Ibilgailua, bilaketa, modeloaBarne: true)
                || a.Plaza.Zenbakia.Contains(bilaketa, StringComparison.OrdinalIgnoreCase)).ToList();
        IrteeraZerrenda.ItemsSource = emaitzak;
        IrteeraKopurua.Text = $"{emaitzak.Count} ibilgailu";
    }

    /// <summary>Sarrerako bilaketa aldatzean zerrenda iragazten du.</summary>
    /// <param name="sender">Sarrerako bilatzailea.</param>
    /// <param name="e">Bilaketaren aurreko eta uneko testua.</param>
    private void SarreraBilaketaAldatuta(object? sender, TextChangedEventArgs e)
    {
        // XAML hasieratzean ere gertaera sor daiteke; kontrolak prest egon behar dira.
        if (SarreraZerrenda is not null && SarreraKopurua is not null)
            SarreraIragazi();
    }

    /// <summary>Irteerako bilaketa aldatzean zerrenda iragazten du.</summary>
    /// <param name="sender">Irteerako bilatzailea.</param>
    /// <param name="e">Bilaketaren aurreko eta uneko testua.</param>
    private void IrteeraBilaketaAldatuta(object? sender, TextChangedEventArgs e)
    {
        // XAML hasieratzean kontrolak prest ez badaude, ez du zerrenda iragazten.
        if (IrteeraZerrenda is not null && IrteeraKopurua is not null)
            IrteeraIragazi();
    }

    /// <summary>Hautatutako ibilgailuaren matrikula bete eta plaza bat proposatzen du.</summary>
    /// <param name="sender">Sarrerako zerrenda.</param>
    /// <param name="e">Hautatutako ibilgailuaren informazioa.</param>
    private async void SarrerakoIbilgailuaHautatua(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Ibilgailua ibilgailua)
        {
            SarreraMatrikula.Text = ibilgailua.Matrikula;
            await PlazaProposamenaEgin();
        }
    }

    /// <summary>Hautatutako aparkatzearen matrikula bete eta irteera kalkulatzen du.</summary>
    /// <param name="sender">Irteerako zerrenda.</param>
    /// <param name="e">Hautatutako aparkatzearen informazioa.</param>
    private async void IrteerakoIbilgailuaHautatua(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Aparkatzea aparkatzea)
        {
            IrteeraMatrikula.Text = aparkatzea.Ibilgailua.Matrikula;
            await IrteerarenAurreikuspenaEgin();
        }
    }

    /// <summary>Sarrerako matrikula aldatzean aurreko proposamena baliogabetzen du.</summary>
    /// <param name="sender">Sarrerako matrikula-eremua.</param>
    /// <param name="e">Matrikularen aurreko eta uneko testua.</param>
    private void SarreraTestuaAldatuta(object? sender, TextChangedEventArgs e)
    {
        SarreraGarbitu();
        // Eskuz sartutako matrikula hautatutakoaren desberdina bada, hautapena kentzen du.
        if (SarreraZerrenda?.SelectedItem is Ibilgailua ibilgailua &&
            !string.Equals(ibilgailua.Matrikula, e.NewTextValue?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            SarreraZerrenda.SelectedItem = null;
        }
    }

    /// <summary>Irisgarritasun-aukera aldatzean aurreko proposamena baliogabetzen du.</summary>
    /// <param name="sender">Irisgarritasunaren etengailua.</param>
    /// <param name="e">Etengailuaren egoera berria.</param>
    private void SarreraAukeraAldatuta(object? sender, ToggledEventArgs e) => SarreraGarbitu();

    /// <summary>Sarrera-proposamena eta baieztapen-botoia garbitzen ditu.</summary>
    private void SarreraGarbitu()
    {
        _proposatutakoPlaza = null;
        _proposatutakoMatrikula = null;
        // Kontrolak prest badaude, baieztapena desgaitu eta aurreko fitxa ezkutatzen du.
        if (SarreraBaieztatuBotoia is not null)
            SarreraBaieztatuBotoia.IsEnabled = false;
        if (ProposamenFitxa is not null)
        {
            ProposamenFitxa.IsVisible = false;
            ProposamenFitxa.BindingContext = null;
        }
        if (SarreraMezua is not null)
            SarreraMezua.IsVisible = true;
    }

    /// <summary>Eskuzko matrikularako plaza-proposamena eskatzen du.</summary>
    /// <param name="sender">Plaza proposatzeko botoia.</param>
    /// <param name="e">Botoiaren gertaera.</param>
    private async void PlazaProposatu(object? sender, EventArgs e) => await PlazaProposamenaEgin();

    /// <summary>Plaza libre bateragarria kontsultatu eta fitxan erakusten du.</summary>
    private async Task PlazaProposamenaEgin()
    {
        SarreraGarbitu();
        try
        {
            // Kudeatzaileak matrikula, aparkatze aktiboa eta plazaren bateragarritasuna egiaztatzen ditu.
            var plaza = Kudeatzailea.PlazaProposatu(SarreraMatrikula.Text, Irisgarria.IsToggled);
            // Proposamena matrikula normalizatuarekin lotzen du, baieztapenean erabiltzeko.
            _proposatutakoPlaza = plaza.Zenbakia;
            _proposatutakoMatrikula = SarreraMatrikula.Text?.Trim().ToUpperInvariant();
            ProposamenFitxa.BindingContext = plaza;
            SarreraMezua.IsVisible = false;
            ProposamenFitxa.IsVisible = true;
            SarreraBaieztatuBotoia.IsEnabled = true;
        }
        catch (InvalidOperationException ex)
        {
            // Aurreko proposamena garbituta dago; errorea erakutsi eta baieztapena desgaituta uzten du.
            await DisplayAlertAsync("Sarrera", ex.Message, "Ados");
        }
    }

    /// <summary>Proposatutako sarrera gordetzen du eta bi zerrendak eguneratzen ditu.</summary>
    /// <param name="sender">Sarrera baieztatzeko botoia.</param>
    /// <param name="e">Botoiaren gertaera.</param>
    private async void SarreraBaieztatu(object? sender, EventArgs e)
    {
        // Plaza eta matrikula baieztatzeko prest ez badaude, ez du sarrerarik gordetzen.
        if (_proposatutakoPlaza is null || _proposatutakoMatrikula is null)
            return;
        string zenbakia = _proposatutakoPlaza;
        try
        {
            // Kudeatzaileak proposatutako plaza berriro baliozkotu eta sarrera gordetzen du.
            Kudeatzailea.SarreraErregistratu(_proposatutakoMatrikula, zenbakia, Irisgarria.IsToggled);
        }
        catch (InvalidOperationException ex)
        {
            // Baliozkotzeak huts egiten badu, proposamena baliogabetu eta errorea erakusten du.
            SarreraGarbitu();
            await DisplayAlertAsync("Sarrera", ex.Message, "Ados");
            return;
        }

        SarreraMatrikula.Text = "";
        ZerrendakEguneratu();
        await DisplayAlertAsync("Sarrera", $"Sarrera gordeta. Plaza: {zenbakia}", "Ados");
    }

    /// <summary>Irteerako matrikula aldatzean aurreko kalkulua baliogabetzen du.</summary>
    /// <param name="sender">Irteerako matrikula-eremua.</param>
    /// <param name="e">Matrikularen aurreko eta uneko testua.</param>
    private void IrteeraTestuaAldatuta(object? sender, TextChangedEventArgs e)
    {
        IrteeraGarbitu();
        // Eskuzko matrikula hautatutako aparkatzearenarekin bat ez badator, hautapena kentzen du.
        if (IrteeraZerrenda?.SelectedItem is Aparkatzea aparkatzea &&
            !string.Equals(aparkatzea.Ibilgailua.Matrikula, e.NewTextValue?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            IrteeraZerrenda.SelectedItem = null;
        }
    }

    /// <summary>Irteera-kalkulua eta baieztapen-botoia garbitzen ditu.</summary>
    private void IrteeraGarbitu()
    {
        _irteerarakoMatrikula = null;
        // Kontrolak prest badaude, aurreko kalkulua ezkutatu eta baieztapena desgaitzen du.
        if (IrteeraBaieztatuBotoia is not null)
            IrteeraBaieztatuBotoia.IsEnabled = false;
        if (IrteeraFitxa is not null)
            IrteeraFitxa.IsVisible = false;
        if (IrteeraMezua is not null)
            IrteeraMezua.IsVisible = true;
    }

    /// <summary>Eskuz sartutako matrikularen irteera kalkulatzen du.</summary>
    /// <param name="sender">Irteera kalkulatzeko botoia.</param>
    /// <param name="e">Botoiaren gertaera.</param>
    private async void IrteeraKalkulatu(object? sender, EventArgs e) => await IrteerarenAurreikuspenaEgin();

    /// <summary>Aparkatze aktiboaren sarrera-data, iraupena eta zenbatekoa erakusten ditu.</summary>
    private async Task IrteerarenAurreikuspenaEgin()
    {
        IrteeraGarbitu();
        try
        {
            // Tarifa eta iraupena kudeatzailean kalkulatzen dira, datu-basea aldatu gabe.
            var aurreikuspena = Kudeatzailea.IrteeraAurreikusi(IrteeraMatrikula.Text, out DateTime sarreraData);
            // Kalkulua matrikula normalizatuarekin lotu eta iraupena egun, ordu eta minututan erakusten du.
            _irteerarakoMatrikula = IrteeraMatrikula.Text?.Trim().ToUpperInvariant();
            IrteeraSarreraData.Text = sarreraData.ToString("dd/MM/yyyy HH:mm");
            IrteeraPlaza.Text = aurreikuspena.Plaza;
            var iraupena = aurreikuspena.Iraupena;
            IrteeraIraupena.Text = $"{iraupena.Days} egun, {iraupena.Hours} h {iraupena.Minutes} min";
            IrteeraZenbatekoa.Text = $"{aurreikuspena.Zenbatekoa:N2} €";
            IrteeraMezua.IsVisible = false;
            IrteeraFitxa.IsVisible = true;
            IrteeraBaieztatuBotoia.IsEnabled = true;
        }
        catch (InvalidOperationException ex)
        {
            // Aparkatze aktiborik edo baliozko kalkulurik ez badago, ezin da irteera baieztatu.
            await DisplayAlertAsync("Irteera", ex.Message, "Ados");
        }
    }

    /// <summary>Irteera eta ordainketa gordetzen ditu eta bi zerrendak berritzen ditu.</summary>
    /// <param name="sender">Irteera baieztatzeko botoia.</param>
    /// <param name="e">Botoiaren gertaera.</param>
    private async void IrteeraBaieztatu(object? sender, EventArgs e)
    {
        // Aurreikuspenik gabe ezin da irteerarik baieztatu.
        if (_irteerarakoMatrikula is null)
            return;
        decimal ordainduta;
        try
        {
            // Benetako irteera-unean kalkulatutako zenbatekoa gordetzen du kudeatzaileak.
            ordainduta = Kudeatzailea.IrteeraErregistratu(_irteerarakoMatrikula);
        }
        catch (InvalidOperationException ex)
        {
            // Irteera gordetzean baliozkotzeak huts egiten badu, kalkulua baliogabetzen du.
            IrteeraGarbitu();
            await DisplayAlertAsync("Irteera", ex.Message, "Ados");
            return;
        }

        IrteeraMatrikula.Text = "";
        ZerrendakEguneratu();
        await DisplayAlertAsync("Irteera", $"Irteera gordeta. Ordainduta: {ordainduta:N2} €", "Ados");
    }
}