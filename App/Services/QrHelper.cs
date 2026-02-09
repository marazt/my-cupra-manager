using System.Globalization;
using IbanNet.Builders;
using IbanNet.Registry;

namespace App.Services;

public record struct QrHelper(string Name, decimal Price, string QrCodeData)
{
    public static QrHelper Generate(
        string name,
        string accountNumber,
        decimal price,
        string variableSymbol,
        string text,
        string recipientName,
        string recipientEmail
        )
    {
        // Convert account number to IBAN
        var parts = accountNumber.Split(['-', '/'], StringSplitOptions.RemoveEmptyEntries);
        var iban = new IbanBuilder()
            .WithCountry("CZ", IbanRegistry.Default)
            .WithBankAccountNumber(parts.Length == 2 ? parts[0] : parts[0].PadLeft(6, '0') + parts[1].PadLeft(10, '0'))
            .WithBankIdentifier(parts[^1])
            .Build();

        var qrCodeData = $"SPD*1.0*" +
                         $"ACC:{iban}*" +
                         $"AM:{price.ToString("0.00", CultureInfo.InvariantCulture)}*" +
                         $"CC:CZK*" +
                         $"PT:IP*" +
                         $"X-VS:{variableSymbol}*" +
                         $"RN:{recipientName}*" +
                         $"NTA:{recipientEmail}*" +
                         $"MSG:{text}*";
        return new QrHelper(name, price, qrCodeData);
    }
}
