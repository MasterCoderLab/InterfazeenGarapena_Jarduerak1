using I01_14_LurpekoParkingKudeaketa.Resources.Strings;

namespace I01_14_LurpekoParkingKudeaketa.Ereduak;

/// <summary>
/// Aparkalekuko plaza baten kokapena, mota, egoera eta esleitutako ibilgailua gordetzen ditu.
/// </summary>
public class Plaza
{
    /// <summary>Plazaren identifikatzailea.</summary>
    public string Zenbakia { get; }

    /// <summary>Plaza dagoen solairua.</summary>
    public int Solairua { get; }

    /// <summary>Plazaren mota.</summary>
    public PlazaMota Mota { get; }

    /// <summary>Plazaren uneko egoera.</summary>
    public PlazaEgoera Egoera { get; }

    /// <summary>Plazan dagoen ibilgailua edo null.</summary>
    public Ibilgailua? Ibilgailua { get; }

    /// <summary>Plazaren motaren izen lokalizatua.</summary>
    public string MotaIzena => Mota switch
    {
        PlazaMota.Autoa => AppResources.Car,
        PlazaMota.Motorra => AppResources.Motorcycle,
        PlazaMota.MugikortasunUrrikoa => AppResources.Accessible,
        PlazaMota.Elektrikoa => AppResources.Electric,

        // Aurreikusi gabeko motetarako enumaren izena erabiltzen du.
        _ => Mota.ToString()
    };

    /// <summary>Plazaren egoeraren izen lokalizatua.</summary>
    public string EgoeraIzena => Egoera switch
    {
        PlazaEgoera.Libre => AppResources.Available,
        PlazaEgoera.Okupatuta => AppResources.Occupied,
        PlazaEgoera.Erreserbatuta => AppResources.Reserved,
        PlazaEgoera.MantentzeLanetan => AppResources.Maintenance,

        // Aurreikusi gabeko egoeretarako enumaren izena erabiltzen du.
        _ => Egoera.ToString()
    };

    /// <summary>Solairuaren zenbakia lokalizatutako testuan erakusten du.</summary>
    public string SolairuIzena =>
        string.Format(AppResources.FloorFormat, Solairua);

    /// <summary>Plaza bat sortzen du eta okupazio-datuak baliozkotzen ditu.</summary>
    /// <param name="zenbakia">Plazaren identifikatzailea.</param>
    /// <param name="solairua">Plaza dagoen solairua.</param>
    /// <param name="mota">Plazaren mota.</param>
    /// <param name="egoera">Plazaren une honetako egoera.</param>
    /// <param name="ibilgailua">Plazan dagoen ibilgailua, okupatuta badago.</param>
    /// <exception cref="ArgumentException">Okupazio-datuak bat ez datozenean.</exception>
    public Plaza(string zenbakia, int solairua, PlazaMota mota,
        PlazaEgoera egoera, Ibilgailua? ibilgailua = null)
    {
        // Okupatutako plazak ibilgailua izan behar du.
        // Gainerako egoeretan ezin da ibilgailurik esleituta egon.
        if ((egoera == PlazaEgoera.Okupatuta) != (ibilgailua is not null))
        {
            throw new ArgumentException("Plazaren egoera eta ibilgailua ez datoz bat.");
        }

        Zenbakia = zenbakia;
        Solairua = solairua;
        Mota = mota;
        Egoera = egoera;
        Ibilgailua = ibilgailua;
    }
}
