using Newtonsoft.Json;

namespace Client;

public class OidcConfiguration
{
    [JsonProperty("issuer")]
    public string Issuer { get; set; }

    [JsonProperty("authorization_endpoint")]
    public string AuthorizationEndpoint { get; set; }

    [JsonProperty("token_endpoint")]
    public string TokenEndpoint { get; set; }

    [JsonProperty("userinfo_endpoint")]
    public string UserinfoEndpoint { get; set; }

    [JsonProperty("jwks_uri")]
    public string JwksUri { get; set; }

    [JsonProperty("scopes_supported")]
    public List<string> ScopesSupported { get; set; }

    [JsonProperty("response_types_supported")]
    public List<string> ResponseTypesSupported { get; set; }

    [JsonProperty("grant_types_supported")]
    public List<string> GrantTypesSupported { get; set; }

    [JsonProperty("acr_values_supported")]
    public List<string> AcrValuesSupported { get; set; }

    [JsonProperty("subject_types_supported")]
    public List<string> SubjectTypesSupported { get; set; }

    [JsonProperty("id_token_signing_alg_values_supported")]
    public List<string> IdTokenSigningAlgValuesSupported { get; set; }

    [JsonProperty("token_endpoint_auth_methods_supported")]
    public List<string> TokenEndpointAuthMethodsSupported { get; set; }

    [JsonProperty("claims_supported")]
    public List<string> ClaimsSupported { get; set; }

    [JsonProperty("ui_locales_supported")]
    public List<string> UiLocalesSupported { get; set; }

    [JsonProperty("revocation_endpoint")]
    public string RevocationEndpoint { get; set; }

    [JsonProperty("code_challenge_methods_supported")]
    public List<string> CodeChallengeMethodsSupported { get; set; }

    [JsonProperty("end_session_endpoint")]
    public string EndSessionEndpoint { get; set; }
}
