namespace Management.Dtos;

public class AppConfigDto : MyCupraCredentialsDto
{
    public string SyncfusionLicenseKey { get; set; }

    public string AllowedEmails { get; set; }

    public double FuelPrice { get; set; }

    public int DefaultNumberOfTravellers { get; set; }

    public string QrPaymentAccountNumber { get; set; }

    public string QrPaymentVariableSymbol { get; set; }

    public string QrPaymentText { get; set; }

    public string QrPaymentRecipientName { get; set; }

    public string QrPaymentRecipientEmail { get; set; }
}
