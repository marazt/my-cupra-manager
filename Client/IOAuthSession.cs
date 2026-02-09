namespace Client;

public interface IOAuthSession
{
    string? UserId { get; }
    Task Login();
    Task<HttpClient> GetHttpClientForRequest();
}
