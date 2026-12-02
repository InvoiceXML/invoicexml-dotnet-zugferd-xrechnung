// Tells what a file is, for example an attachment from an inbound mailbox: a ZUGFeRD PDF, an
// XRechnung or other e-invoice XML, a regular PDF or anything else. When it is an e-invoice, the
// example validates it with the method the detection points to and prints the verdict.

using InvoiceXml.Zugferd.XRechnung;

// Replace these values with your own.
const string ApiKey = "YOUR_API_KEY";
const string FilePath = @"C:\invoices\attachment.pdf"; // any file type works

using var client = new ZugferdXRechnungClient(ApiKey);

try
{
    var file = await File.ReadAllBytesAsync(FilePath);
    var fileName = Path.GetFileName(FilePath);

    // 1. What the file is. The type is read from the content, not the file name.
    var meta = await client.ExtractMetaAsync(file, fileName);

    Console.WriteLine($"Type:           {meta.Type}");
    Console.WriteLine($"E-invoice:      {meta.IsEInvoice}");
    Console.WriteLine($"Syntax:         {meta.Syntax}");
    Console.WriteLine($"Profile:        {meta.Profile}");
    Console.WriteLine($"Validate with:  {meta.ValidateWith}");
    Console.WriteLine($"Attachments:    {meta.HasAttachments}");

    if (!meta.IsEInvoice)
    {
        Console.WriteLine("The file is no e-invoice, so there is nothing to validate.");
        return;
    }

    // 2. Validate it with the method that matches the detected endpoint.
    InvoiceValidationResult result;
    switch (meta.ValidateWith)
    {
        case "/v1/validate/zugferd":
            result = await client.ValidateZugferdAsync(file, fileName);
            break;
        case "/v1/validate/xrechnung":
            result = await client.ValidateXRechnungAsync(file, fileName);
            break;
        default:
            Console.WriteLine($"This package has no method for {meta.ValidateWith}; call that endpoint directly to validate the file.");
            return;
    }

    Console.WriteLine($"{(result.Valid ? "Valid" : "Not valid")}. {result.Detail}");
    foreach (var error in result.Errors)
        Console.WriteLine($"  error   [{error.Rule}] {error.Message}");
    foreach (var warning in result.Warnings)
        Console.WriteLine($"  warning [{warning.Rule}] {warning.Message}");
}
catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
{
    Console.WriteLine($"Could not find {FilePath}.");
    Console.WriteLine("Set FilePath at the top of Program.cs to a file on your machine.");
}
catch (InvoiceXmlApiException ex)
{
    // For example an invalid API key, or a PDF that cannot be opened.
    Console.WriteLine($"The API refused the request: {ex.Message}");
}
