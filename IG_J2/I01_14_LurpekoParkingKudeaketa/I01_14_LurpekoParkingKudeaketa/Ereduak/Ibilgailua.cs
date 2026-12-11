namespace I01_14_LurpekoParkingKudeaketa.Ereduak;

/// <summary>
/// Ibilgailuaren identifikazio-datuak, ezaugarriak eta jabea gordetzen ditu.
/// Propietateak irakurtzeko soilik dira.
/// </summary>
public class Ibilgailua
{
    /// <summary>Ibilgailuaren matrikula.</summary>
    public string Matrikula { get; }

    /// <summary>Ibilgailuaren marka.</summary>
    public string Marka { get; }

    /// <summary>Ibilgailuaren modeloa.</summary>
    public string Modeloa { get; }

    /// <summary>Ibilgailuaren kolorea.</summary>
    public string Kolorea { get; }

    /// <summary>Ibilgailuaren jabea.</summary>
    public Bezeroa Jabea { get; }

    /// <summary>Ibilgailu mota.</summary>
    public IbilgailuMota Mota { get; }

    /// <summary>Ibilgailua elektrikoa den adierazten du.</summary>
    public bool ElektrikoaDa { get; }

    /// <summary>Ibilgailu bat sortzen du emandako datuekin.</summary>
    /// <param name="matrikula">Ibilgailuaren matrikula.</param>
    /// <param name="marka">Ibilgailuaren marka.</param>
    /// <param name="modeloa">Ibilgailuaren modeloa.</param>
    /// <param name="kolorea">Ibilgailuaren kolorea.</param>
    /// <param name="jabea">Ibilgailuaren jabea.</param>
    /// <param name="mota">Ibilgailu mota.</param>
    /// <param name="elektrikoaDa">Ibilgailua elektrikoa den adierazten du.</param>
    public Ibilgailua(string matrikula, string marka, string modeloa,
        string kolorea, Bezeroa jabea, IbilgailuMota mota, bool elektrikoaDa)
    {
        // Matrikula normalizatzen du hutsuneak eta maiuskulen
        // zein minuskulen arteko desberdintasunak saihesteko.
        Matrikula = matrikula.Trim().ToUpperInvariant();
        Marka = marka;
        Modeloa = modeloa;
        Kolorea = kolorea;
        Jabea = jabea;
        Mota = mota;
        ElektrikoaDa = elektrikoaDa;
    }
}
