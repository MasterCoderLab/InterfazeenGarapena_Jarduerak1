namespace I01_14_LurpekoParkingKudeaketa.Ereduak;

/// <summary>
/// Aparkalekuan erregistratutako bezero bat adierazten du.
/// Bezeroaren identifikazio- eta harreman-datuak gordetzen ditu.
/// Propietateak irakurtzeko soilik dira.
/// </summary>
public class Bezeroa
{
    /// <summary>
    /// Bezeroaren identifikazio-zenbakia.
    /// </summary>
    public string Nan { get; }

    /// <summary>
    /// Bezeroaren izena.
    /// </summary>
    public string Izena { get; }

    /// <summary>
    /// Bezeroaren abizenak.
    /// </summary>
    public string Abizenak { get; }

    /// <summary>
    /// Harremanetarako telefonoa.
    /// </summary>
    public string Telefonoa { get; }

    /// <summary>
    /// Bezeroaren helbide elektronikoa.
    /// </summary>
    public string Emaila { get; }

    /// <summary>
    /// Kate-interpolazioaren bidez izena eta abizenak
    /// elkartzen ditu, izen osoa lortzeko.
    /// </summary>
    public string IzenOsoa => $"{Izena} {Abizenak}";

    /// <summary>
    /// Bezero bat sortzen du emandako datuekin.
    /// </summary>
    /// <param name="nan">Bezeroaren NANa.</param>
    /// <param name="izena">Bezeroaren izena.</param>
    /// <param name="abizenak">Bezeroaren abizenak.</param>
    /// <param name="telefonoa">Harremanetarako telefonoa.</param>
    /// <param name="emaila">Helbide elektronikoa.</param>
    public Bezeroa(string nan, string izena, string abizenak,
        string telefonoa, string emaila)
    {
        Nan = nan;
        Izena = izena;
        Abizenak = abizenak;
        Telefonoa = telefonoa;
        Emaila = emaila;
    }
}
