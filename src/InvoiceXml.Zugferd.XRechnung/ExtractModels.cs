namespace InvoiceXml.Zugferd.XRechnung;

/// <summary>
/// What a file is, returned by
/// <see cref="ZugferdXRechnungClient.ExtractMetaAsync(byte[], string?, System.Threading.CancellationToken)"/>.
/// Every readable file gets this result, e-invoice or not.
/// </summary>
public sealed class ExtractMetaResponse
{
    /// <summary>
    /// The kind of file: <c>hybrid-pdf</c> (a ZUGFeRD, Factur-X or XRechnung invoice XML inside a PDF),
    /// <c>xml</c> (a CII or UBL e-invoice), <c>pdf</c> (a PDF without an invoice XML) or
    /// <c>other</c> (anything else).
    /// </summary>
    public string Type { get; set; } = "";

    /// <summary>True when the file is an e-invoice: <see cref="Type"/> is <c>hybrid-pdf</c> or <c>xml</c>.</summary>
    public bool IsEInvoice { get; set; }

    /// <summary>The syntax of the invoice XML, <c>cii</c> or <c>ubl</c>. Null when the file is no e-invoice.</summary>
    public string? Syntax { get; set; }

    /// <summary>
    /// The profile the invoice declares, for example <c>en16931</c>, <c>basic</c>, <c>extended</c>,
    /// <c>xrechnung</c> or <c>peppol-bis-3</c>. Null when the file is no e-invoice, or when the invoice
    /// declares no profile or one that is not known.
    /// </summary>
    public string? Profile { get; set; }

    /// <summary>The specification identifier exactly as the invoice declares it. Null when the file is no e-invoice or the invoice declares none.</summary>
    public string? CustomizationId { get; set; }

    /// <summary>
    /// The validation endpoint to call next, for example <c>/v1/validate/zugferd</c> or
    /// <c>/v1/validate/xrechnung</c>. Null when the file is no e-invoice.
    /// </summary>
    public string? ValidateWith { get; set; }

    /// <summary>
    /// True when the invoice XML embeds supporting documents, which
    /// <see cref="ZugferdXRechnungClient.ExtractAttachmentsAsync(byte[], string?, System.Threading.CancellationToken)"/> returns.
    /// </summary>
    public bool HasAttachments { get; set; }
}
