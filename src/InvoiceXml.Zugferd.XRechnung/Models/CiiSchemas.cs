namespace InvoiceXml.Zugferd.XRechnung;

/// <summary>
/// Values for <see cref="CiiOptions.Schema"/>, the schema the CII XML from
/// <see cref="ZugferdXRechnungClient.CreateCiiAsync"/> is validated against.
/// </summary>
public static class CiiSchemas
{
    /// <summary>Generic UN/CEFACT CII D16B schema (the default).</summary>
    public const string D16b = "d16b";

    /// <summary>ZUGFeRD profile schema.</summary>
    public const string Zugferd = "zugferd";

    /// <summary>Factur-X profile schema.</summary>
    public const string FacturX = "facturx";
}
