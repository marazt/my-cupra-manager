namespace App.Dtos;

public class GoogleAuthDto
{
    public string ClientId { get; set; } = null!; // 
    public string ClientSecret { get; set; } = null!; // 

    public string AuthorizationEndpoint { get; set; } = null!; // 
    // public string CallbackPath { get; set; } = null!; // signin-google
}
