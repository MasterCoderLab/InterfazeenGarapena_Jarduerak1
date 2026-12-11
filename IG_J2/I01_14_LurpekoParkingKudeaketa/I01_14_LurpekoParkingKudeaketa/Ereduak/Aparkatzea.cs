namespace I01_14_LurpekoParkingKudeaketa.Ereduak;

/// <summary>
/// Ibilgailu baten uneko aparkatzea edo amaitutako aparkatzea gordetzen du.
/// </summary>
public class Aparkatzea
{
    /// <summary>Aparkatutako ibilgailua.</summary>
    public Ibilgailua Ibilgailua { get; }

    /// <summary>Ibilgailuak erabilitako plaza.</summary>
    public Plaza Plaza { get; }

    /// <summary>Sarrera-eguna eta ordua.</summary>
    public DateTime SarreraData { get; }

    /// <summary>Irteera-eguna eta ordua, aparkatzea amaitu bada.</summary>
    public DateTime? IrteeraData { get; }

    /// <summary>Aparkatzeagatik ordaindutako zenbatekoa eurotan.</summary>
    public decimal? OrdaindutakoZenbatekoa { get; }

    /// <summary>IrteeraData null bada, aparkatzea aktibo dago.</summary>
    public bool AktiboDa => IrteeraData is null;

    /// <summary>Aparkatze-erregistro bat sortzen du, datak eta ordainketa baliozkotuz.</summary>
    /// <param name="ibilgailua">Aparkatu den ibilgailua.</param>
    /// <param name="plaza">Erabilitako plaza.</param>
    /// <param name="sarreraData">Sarrera-eguna eta ordua.</param>
    /// <param name="irteeraData">Irteera-eguna eta ordua, amaitu bada.</param>
    /// <param name="ordaindutakoZenbatekoa">Ordaindutako euroak, amaitu bada.</param>
    /// <exception cref="ArgumentException">Data edo ordainketa baliogabea denean.</exception>
    public Aparkatzea(Ibilgailua ibilgailua, Plaza plaza, DateTime sarreraData,
        DateTime? irteeraData = null, decimal? ordaindutakoZenbatekoa = null)
    {
        // Irteera-data ezin da sarrera-data baino lehenagokoa izan.
        if (irteeraData.HasValue && irteeraData.Value < sarreraData)
        {
            throw new ArgumentException("Irteera ezin da sarrera baino lehenagokoa izan.");
        }

        // Irteera eta ordainketa batera zehaztu behar dira,
        // eta ordaindutako zenbatekoa ezin da negatiboa izan.
        if (irteeraData.HasValue != ordaindutakoZenbatekoa.HasValue
            || ordaindutakoZenbatekoa < 0)
        {
            throw new ArgumentException("Irteera eta ordainketa koherenteak izan behar dira.");
        }

        Ibilgailua = ibilgailua;
        Plaza = plaza;
        SarreraData = sarreraData;
        IrteeraData = irteeraData;
        OrdaindutakoZenbatekoa = ordaindutakoZenbatekoa;
    }
}
