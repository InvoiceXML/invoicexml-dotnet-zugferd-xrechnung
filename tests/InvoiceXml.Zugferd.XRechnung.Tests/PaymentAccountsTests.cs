using System.Text.Json;

namespace InvoiceXml.Zugferd.XRechnung.Tests;

public class PaymentAccountsTests
{
#pragma warning disable CS0618 // The obsolete single-account properties are what these tests cover.
    [Fact]
    public void Obsolete_setters_create_the_first_account_when_the_list_is_empty()
    {
        var details = new PaymentDetails
        {
            PaymentAccountIdentifier = "DE89370400440532013000",
            PaymentAccountName = "Muster GmbH",
            Bic = "COBADEFFXXX",
        };

        var account = Assert.Single(details.PaymentAccounts);
        Assert.Equal("DE89370400440532013000", account.PaymentAccountIdentifier);
        Assert.Equal("Muster GmbH", account.PaymentAccountName);
        Assert.Equal("COBADEFFXXX", account.Bic);
        Assert.Equal("DE89370400440532013000", details.PaymentAccountIdentifier);
    }

    [Fact]
    public void Obsolete_setters_update_the_first_account_and_leave_the_others()
    {
        var details = new PaymentDetails
        {
            PaymentAccounts =
            {
                new PaymentAccount { PaymentAccountIdentifier = "DE89370400440532013000" },
                new PaymentAccount { PaymentAccountIdentifier = "AT611904300234573201" },
            },
        };

        details.Bic = "COBADEFFXXX";
        details.PaymentAccountIdentifier = "DE27100777770209299700";

        Assert.Equal(2, details.PaymentAccounts.Count);
        Assert.Equal("DE27100777770209299700", details.PaymentAccounts[0].PaymentAccountIdentifier);
        Assert.Equal("COBADEFFXXX", details.PaymentAccounts[0].Bic);
        Assert.Equal("AT611904300234573201", details.PaymentAccounts[1].PaymentAccountIdentifier);
        Assert.Null(details.PaymentAccounts[1].Bic);
    }

    [Fact]
    public void Clearing_an_obsolete_property_on_an_empty_list_adds_no_account()
    {
        var details = new PaymentDetails { Bic = null };

        Assert.Empty(details.PaymentAccounts);
        Assert.Null(details.Bic);
    }

    [Fact]
    public async Task Request_carries_payment_accounts_and_no_single_account_keys()
    {
        var (client, handler) = TestData.CreateClient();
        handler.ReplyFile(TestData.Pdf, "application/pdf", "invoice.pdf");
        var invoice = TestData.Invoice();
        invoice.PaymentDetails = new PaymentDetails
        {
            PaymentMeansCode = PaymentMeansCodes.SepaCreditTransfer,
            PaymentAccountIdentifier = "DE89370400440532013000",
            Bic = "COBADEFFXXX",
        };
        invoice.PaymentDetails.PaymentAccounts.Add(new PaymentAccount { PaymentAccountIdentifier = "AT611904300234573201" });

        await client.CreateZugferdAsync(invoice);

        using var json = JsonDocument.Parse(handler.Requests[0].Body);
        var payment = json.RootElement.GetProperty("invoice").GetProperty("paymentDetails");
        var accounts = payment.GetProperty("paymentAccounts");
        Assert.Equal(2, accounts.GetArrayLength());
        Assert.Equal("DE89370400440532013000", accounts[0].GetProperty("paymentAccountIdentifier").GetString());
        Assert.Equal("COBADEFFXXX", accounts[0].GetProperty("bic").GetString());
        Assert.Equal("AT611904300234573201", accounts[1].GetProperty("paymentAccountIdentifier").GetString());
        Assert.False(payment.TryGetProperty("paymentAccountIdentifier", out _));
        Assert.False(payment.TryGetProperty("paymentAccountName", out _));
        Assert.False(payment.TryGetProperty("bic", out _));
    }

    [Fact]
    public async Task Response_payment_accounts_are_read_into_the_list()
    {
        var (client, handler) = TestData.CreateClient();
        handler.ReplyJson(
            """
            {
              "invoice": {
                "invoiceNumber": "RE-2026-0815",
                "paymentDetails": {
                  "paymentMeansCode": "58",
                  "paymentAccounts": [
                    { "paymentAccountIdentifier": "DE89370400440532013000", "paymentAccountName": "Muster GmbH", "bic": "COBADEFFXXX" },
                    { "paymentAccountIdentifier": "AT611904300234573201" }
                  ]
                }
              }
            }
            """);

        var invoice = await client.ExtractJsonAsync(TestData.Pdf);

        var details = Assert.IsType<PaymentDetails>(invoice.PaymentDetails);
        Assert.Equal(2, details.PaymentAccounts.Count);
        Assert.Equal("Muster GmbH", details.PaymentAccounts[0].PaymentAccountName);
        Assert.Equal("COBADEFFXXX", details.PaymentAccounts[0].Bic);
        Assert.Equal("AT611904300234573201", details.PaymentAccounts[1].PaymentAccountIdentifier);
        Assert.Equal("DE89370400440532013000", details.PaymentAccountIdentifier);
    }
#pragma warning restore CS0618
}
