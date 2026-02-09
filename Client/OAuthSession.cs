using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using HtmlAgilityPack;
using IdentityModel.Client;
using Management.Dtos;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Client;

public class OAuthSession : IOAuthSession
{
    private const string UnicodeAsciiCharacterSet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const string VwGroupOauthUrl = "https://identity.vwgroup.io";
    private const string ClientId = "3c756d46-f1ba-4d78-9f9a-cff0d5292d51@apps_vw-dilab_com";
    private const string RedirectUri = "cupra://oauth-callback";
    private const string ClientSecret = "eb8814e641c81a2640ad62eeccec11c98effc9bccd4269ab7af338b50a94b3a2";

    private static readonly Dictionary<string, string> LoginHeaders = new()
    {
        {"Content-Type", "application/x-www-form-urlencoded"},
        {"User-Agent", "Mozilla/5.0 (iPhone; CPU iPhone OS 15_5 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Mobile/15E148"},
        {"Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8"},
        {"Accept-Language", "en-US,en;q=0.9"},
        {"Accept-Encoding", "gzip, deflate, br"}
    };


    public string? UserId { get; private set; }

    private readonly CookieContainer _cookieContainer = new();
    private TokenParameters _tokenParameters = new();
    private readonly string _state = GenerateToken();
    private MyCupraCredentialsDto _credentials;

    public OAuthSession(MyCupraCredentialsDto credentials)
    {
        _credentials = credentials;
    }

    public async Task Login()
    {
        var authorizationResponse = await ProcessAuthorizationAndGetAuthorizationResponse(_credentials.MyCupraUsername, _credentials.MyCupraPassword);

        _tokenParameters = ParseAuthorizationCodeResponse(authorizationResponse);

        var oidcConfiguration = await GetOidcConfiguration();

        var httpClient = GetHttpClient(false);

        var response = await httpClient.RequestTokenAsync(new TokenRequest
        {
            Address = oidcConfiguration.TokenEndpoint,
            GrantType = "authorization_code",

            ClientId = ClientId,
            ClientSecret = ClientSecret,

            Parameters =
            {
                {"code", _tokenParameters.Code},
                {"redirect_uri", RedirectUri},
                {"state", _tokenParameters.State},
                {"id_token", _tokenParameters.IdToken ?? string.Empty}
            }
        });

        if (response.IsError) throw new Exception(response.Error);

        _tokenParameters.AccessToken = response.AccessToken;
        _tokenParameters.RefreshToken = response.RefreshToken;
    }

    public async Task<HttpClient> GetHttpClientForRequest()
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var decodedToken = tokenHandler.ReadJwtToken(_tokenParameters.AccessToken);
        var tokenExpirationInUtc = decodedToken.ValidTo;
        var nowInUtc = DateTime.UtcNow;

        if (tokenExpirationInUtc < nowInUtc)
        {
            var oidcConfiguration = await GetOidcConfiguration();

            var refreshHttpClient = GetHttpClient(false);
            var tokenClient = new TokenClient(refreshHttpClient, new TokenClientOptions
            {
                Address = oidcConfiguration.TokenEndpoint,
                ClientId = ClientId,
                ClientSecret = ClientSecret
            });

            var response = await tokenClient.RequestRefreshTokenAsync(_tokenParameters.RefreshToken);
            response.HttpResponse.EnsureSuccessStatusCode();
            _tokenParameters.AccessToken = response.AccessToken;
            _tokenParameters.RefreshToken = response.RefreshToken;
        }

        var httpClient = GetHttpClient(false);
        httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_tokenParameters.AccessToken}");
        httpClient.DefaultRequestHeaders.Add("User-Agent", "OLACupra/2.10.0 (Android 12; sdk_gphone64_x86_64; Google) Mobile");
        httpClient.DefaultRequestHeaders.Add("Accept-Language", "en_GB");
        httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

        return httpClient;
    }

    private async Task<OidcConfiguration> GetOidcConfiguration()
    {
        var httpClient = GetHttpClient(false);
        var discoveryResponse = await httpClient.GetDiscoveryDocumentAsync(VwGroupOauthUrl);
        discoveryResponse.HttpResponse.EnsureSuccessStatusCode();
        return JsonConvert.DeserializeObject<OidcConfiguration>(discoveryResponse.Raw);
    }

    private async Task<string> CreateAuthorizeUrl()
    {
        var oidcConfiguration = await GetOidcConfiguration();

        var requestUrl = new RequestUrl(oidcConfiguration.AuthorizationEndpoint);
        var url = requestUrl.CreateAuthorizeUrl(
            ClientId,
            "code id_token token",
            "openid profile nickname birthdate phone",
            RedirectUri,
            _state,
            GenerateNonce()
        );
        return url;
    }

    private HttpClient GetHttpClient(bool allowAutoRedirect)
    {
        var httpClientHandler = new HttpClientHandler
        {
            AllowAutoRedirect = allowAutoRedirect,
            CookieContainer = _cookieContainer
        };
        return new HttpClient(httpClientHandler);
    }

    private async Task<string?> ProcessAuthorizationAndGetAuthorizationResponse(string? username, string? password)
    {
        // Step 1: Get login form
        var authorizationUrl = await CreateAuthorizeUrl();
        var ok = false;
        string? loginFormResponseText = null;
        var httpClient = GetHttpClient(true);

        while (!ok)
        {
            var step1Response = await httpClient.GetAsync(authorizationUrl);
            if (step1Response.StatusCode == HttpStatusCode.OK)
            {
                ok = true;
                loginFormResponseText = await step1Response.Content.ReadAsStringAsync();
            }
            else if (step1Response.StatusCode == HttpStatusCode.Found)
            {
                authorizationUrl = step1Response.Headers.Location?.ToString();
                if (authorizationUrl == null) throw new Exception("No location header found.");
            }
            else if (step1Response.StatusCode == HttpStatusCode.InternalServerError)
            {
                throw new Exception("Internal server error");
            }
            else
            {
                throw new Exception($"Unexpected status code: {step1Response.StatusCode}");
            }
        }

        var step1Html = new HtmlDocument();
        step1Html.LoadHtml(loginFormResponseText);
        var loginForm = step1Html.DocumentNode.SelectSingleNode("//form[@id='emailPasswordForm']");
        var loginFormActionTarget = loginForm.Attributes["action"];
        var loginFormActionInputs = loginForm.SelectNodes("//input");

        var step1FormData = new Dictionary<string, string?>();

        foreach (var input in loginFormActionInputs)
        {
            var name = input.Attributes["name"];
            var value = input.Attributes["value"];
            if (name != null) step1FormData[name.Value] = value?.Value;
        }

        if (!new List<string> { "_csrf", "relayState", "hmac", "email" }.TrueForAll(x => step1FormData.ContainsKey(x)))
            throw new Exception("Could not find all required input fields in login page");

        // Set email to the provided username
        step1FormData["email"] = username;

        // Step 2: Post login form
        var step2Url = $"https://identity.vwgroup.io{loginFormActionTarget.Value}";
        var content = new FormUrlEncodedContent(step1FormData);
        var request = new HttpRequestMessage(HttpMethod.Post, step2Url)
        {
            Content = content
        };

        foreach (var header in LoginHeaders) request.Headers.TryAddWithoutValidation(header.Key, header.Value);

        httpClient = GetHttpClient(true);

        var step2Response = await httpClient.SendAsync(request);

        if (step2Response.StatusCode != HttpStatusCode.OK)
        {
            if (step2Response.StatusCode == HttpStatusCode.InternalServerError) throw new Exception("Temporary server error during login");

            throw new Exception($"Retrieving credentials page was not successful, status code: {step2Response.StatusCode}.");
        }

        var responseContent = await step2Response.Content.ReadAsStringAsync();

        var step2Html = new HtmlDocument();
        step2Html.LoadHtml(responseContent);
        var templateModelScriptElement = step2Html.DocumentNode.SelectSingleNode("//script[contains(., 'window._IDK')]");

        if (templateModelScriptElement == null) throw new Exception("No template model found");

        string? step2ActionTarget;

        var step2FormData = new Dictionary<string, string?>();

        var templateModelMatch = Regex.Match(templateModelScriptElement.InnerText, "templateModel: (.+),\n");

        if (templateModelMatch.Success)
        {
            var templateModel = JsonConvert.DeserializeObject<Dictionary<string, object>>(templateModelMatch.Groups[1].Value);

            if (templateModel == null) throw new Exception("No template model found");

            if (templateModel.TryGetValue("relayState", out var relayState)) step2FormData["relayState"] = relayState.ToString();

            if (templateModel.TryGetValue("hmac", out var hmac)) step2FormData["hmac"] = hmac.ToString();

            if (templateModel.ContainsKey("emailPasswordForm") && templateModel["emailPasswordForm"] is JObject emailPasswordForm &&
                emailPasswordForm.TryGetValue("email", out var email))
                step2FormData["email"] = email.ToString();

            if (templateModel.ContainsKey("error") && templateModel["error"] != null)
            {
                if (templateModel["error"].ToString() == "validator.email.invalid") throw new Exception("Error during login, email invalid");

                throw new Exception($"Error during login: {templateModel["error"]}");
            }

            if (templateModel.ContainsKey("registerCredentialsPath") && templateModel["registerCredentialsPath"].ToString() == "register")
                throw new Exception($"Error during login, account {username} does not exist");

            if (templateModel.ContainsKey("errorCode")) throw new Exception("Error during login, is the username correct?");

            if (templateModel.TryGetValue("postAction", out var postAction))
                step2ActionTarget = postAction.ToString();
            else
                throw new Exception("Form does not contain postAction");
        }
        else
        {
            throw new Exception("No template model found");
        }

        var csrfTokenMatch = Regex.Match(templateModelScriptElement.InnerText, "csrf_token: '(.+)',\n");
        if (csrfTokenMatch.Success)
            step2FormData["_csrf"] = csrfTokenMatch.Groups[1].Value;
        else
            throw new Exception("No CSRF token found");


        step2FormData["password"] = password;
        if (!new[] { "_csrf", "relayState", "hmac", "email", "password" }.All(x => step2FormData.ContainsKey(x)))
            throw new Exception("Could not find all required input fields in login page");

        // Step 3: Post credentials form
        var login3Url = $"https://identity.vwgroup.io/signin-service/v1/3c756d46-f1ba-4d78-9f9a-cff0d5292d51@apps_vw-dilab_com/{step2ActionTarget}";

        var step3Content = new FormUrlEncodedContent(step2FormData);
        var step3Request = new HttpRequestMessage(HttpMethod.Post, login3Url)
        {
            Content = step3Content
        };

        foreach (var header in LoginHeaders) step3Request.Headers.TryAddWithoutValidation(header.Key, header.Value);

        httpClient = GetHttpClient(false);

        var login3Response = await httpClient.SendAsync(step3Request);

        if (login3Response.StatusCode != HttpStatusCode.Found && login3Response.StatusCode != HttpStatusCode.SeeOther)
        {
            if (login3Response.StatusCode == HttpStatusCode.InternalServerError) throw new Exception("Temporary server error during login");

            throw new Exception($"Forwarding expected (status code 302), but got status code {login3Response.StatusCode}");
        }

        if (login3Response.Headers.Location == null) throw new Exception("No url for forwarding in response headers");

        var step3ResponseParameters = HttpUtility.ParseQueryString(login3Response.Headers.Location.ToString());

        if (!string.IsNullOrEmpty(step3ResponseParameters["error"])) throw new Exception("error");

        if (string.IsNullOrEmpty(step3ResponseParameters["userId"]))
        {
            if (step3ResponseParameters["updated"] == "dataprivacy")
                throw new Exception("You have to login at myvolkswagen.de and accept the terms and conditions");

            throw new Exception("No user id provided");
        }

        UserId = step3ResponseParameters["userId"];

        // Now follow the forwarding until forwarding URL starts with 'weconnect_cupra://authenticated#'
        var afterLoginUrl = login3Response.Headers.Location.ToString();

        string? consentUrl = null;

        httpClient = GetHttpClient(false);

        ok = false;
        while (!ok)
        {
            if (afterLoginUrl.Contains("consent")) consentUrl = afterLoginUrl;

            var afterLoginResponse = await httpClient.GetAsync(afterLoginUrl);
            if (afterLoginResponse.StatusCode == HttpStatusCode.InternalServerError) throw new Exception("Temporary server error during login");

            if (afterLoginResponse.Headers.Location == null)
            {
                if (consentUrl != null)
                    throw new Exception(
                        $"It seems like you need to accept the terms and conditions for the MyCupra service. Try to visit the URL \"{consentUrl}\" or log into the MyCupra smartphone app");

                throw new Exception("No Location for forwarding in response headers");
            }

            afterLoginUrl = afterLoginResponse.Headers.Location.ToString();

            if (afterLoginUrl.StartsWith(RedirectUri)) ok = true;
        }

        var queryUrl = afterLoginUrl.StartsWith(RedirectUri + "/#") ? afterLoginUrl.Replace(RedirectUri + "/#", "https://egal?") : afterLoginUrl;
        return queryUrl;
    }

    private TokenParameters ParseAuthorizationCodeResponse(string? authorizationResponse)
    {
        if (authorizationResponse == null || !authorizationResponse.StartsWith("https://")) throw new Exception();

        var query = new Uri(authorizationResponse).Query;
        Dictionary<string, string?> parameters = HttpUtility.ParseQueryString(query)
            .AllKeys.ToDictionary(k => k, k => HttpUtility.ParseQueryString(query)[k])!;

        if (parameters.GetValueOrDefault("state") != _state) throw new Exception();

        if (parameters.TryGetValue("error", out var error)) throw new Exception(error);

        if (!parameters.TryGetValue("code", out var code)) throw new Exception("Missing code parameter in response.");

        return new TokenParameters
        {
            Code = code!,
            State = parameters["state"]!,
            IdToken = parameters["id_token"],
            AccessToken = parameters["access_token"]
        };
    }

    private static string GenerateNonce(int length = 32)
    {
        var nonceBytes = new byte[length];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(nonceBytes);
        }

        return Convert.ToBase64String(nonceBytes);
    }

    private static string GenerateToken(int length = 30, string chars = UnicodeAsciiCharacterSet)
    {
        using var rng = RandomNumberGenerator.Create();
        var token = new char[length];
        var data = new byte[length];

        rng.GetBytes(data);

        for (var i = 0; i < length; i++)
        {
            var rnd = data[i] % chars.Length;
            token[i] = chars[rnd];
        }

        return new string(token);
    }
}
