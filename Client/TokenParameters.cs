namespace Client;

public class TokenParameters
{
    public string Code { get; set; }

    public string State { get; set; }
    public string? IdToken { get; set; }

    public string? AccessToken { get; set; }

    public string? RefreshToken { get; set; }
}
