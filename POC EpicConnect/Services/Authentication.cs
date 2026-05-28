using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using POC_EpicConnect.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;

namespace POC_EpicConnect.Services
{
    public class Authentication
    {
        private readonly IHttpClientFactory _httpClientFactory;
        //private readonly IConfiguration _configuration;
        private string? _clientId;
        private string? _tokenURL;
        public Authentication(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<SqlResponse<object>> GetAuthToken()
        {
            var response = new SqlResponse<object>();
            try
            {
                //var epicSettings = _configuration.GetSection(UrlConstant.EpicSettings).Get<EpicSettings>();
                _clientId = "YOUR_CLIENT_ID";
                _tokenURL = "https://fhir.epic.com/interconnect-fhir-oauth/oauth2/token";

                var jwt = generateJWTToken(_clientId);

                response = await AuthorizeUser(jwt);
            }
            catch (Exception)
            {
                throw new Exception();
            }
            return response;
        }

        string generateJWTToken(string clientId)
        {
            string pk = UrlConstant.EpicPrivateKeyUrl;

            var privateKey = Convert.FromBase64String(pk);
            using RSA rsa = RSA.Create();
            rsa.ImportRSAPrivateKey(privateKey, out _);

            var signingCredentials = new SigningCredentials(new RsaSecurityKey(rsa), SecurityAlgorithms.RsaSha384)
            {
                CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = false }
            };

            var now = DateTime.Now;
            var issueTime = new DateTimeOffset(now).ToUnixTimeSeconds();
            var expieryTime = new DateTimeOffset(now.AddMinutes(3)).ToUnixTimeSeconds();


            // Add claims in jwt token
            var jwt = new JwtSecurityToken(
                claims: new System.Security.Claims.Claim[] {
                    new System.Security.Claims.Claim(JwtRegisteredClaimNames.Exp, expieryTime.ToString(), ClaimValueTypes.Integer64),
                    new System.Security.Claims.Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new System.Security.Claims.Claim(JwtRegisteredClaimNames.Iss, clientId),
                    new System.Security.Claims.Claim(JwtRegisteredClaimNames.Sub, clientId),
                    new System.Security.Claims.Claim(JwtRegisteredClaimNames.Aud, _tokenURL)
                },
                expires: now.AddMinutes(3),
                signingCredentials: signingCredentials
            );

            string token = new JwtSecurityTokenHandler().WriteToken(jwt);
            return token;
        }



        async Task<SqlResponse<object>> AuthorizeUser(string token)
        {
            var response = new SqlResponse<object>();
            try
            {
                var paramm = new Dictionary<string, string>();
                var url = _tokenURL;
                // Add parameter for Epic API calling with jwt token for authorization and auth-token
                paramm.Add(UrlConstant.EpicHeaderGrantType, UrlConstant.EpicHeaderGrantTypeValue);
                paramm.Add(UrlConstant.EpicHeaderCleintAssertionType, UrlConstant.EpicHeaderCleintAssertionTypeValue);
                paramm.Add(UrlConstant.EpicHeaderCleintAssertion, token);

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(UrlConstant.EpicHeaderMediaType));

                    // Epic API calling
                    HttpResponseMessage httpResponse = await client.PostAsync(url, new FormUrlEncodedContent(paramm)).ConfigureAwait(false); ;

                    if (httpResponse.IsSuccessStatusCode) //success
                    {
                        var resp = httpResponse.Content.ReadAsStringAsync().Result;
                        var res = JsonConvert.DeserializeObject<EpicToken>(resp);

                        response.Data = new { res };
                        response.StatusCode = (int)httpResponse.StatusCode;
                        response.Message = "Token Fetched Successfully";
                    }
                    else // error
                    {
                        var resp = httpResponse.Content.ReadAsStringAsync().Result;
                        var res = JsonConvert.DeserializeObject<EpicToken>(resp);

                        response.Data = new { res };
                        response.StatusCode = (int)httpResponse.StatusCode;
                        response.Message = "Token not Found";
                    }
                }
            }
            catch (Exception ex)
            {

                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response.Message = $"An error occurred: {ex.Message}";
            }
            return response;
        }

        public async Task<SqlResponse<object>> GetValidatedToken()
        {
            // Call GetAuthToken() which returns SqlResponse<EpicToken>
            var response = await GetAuthToken();

            if (response.StatusCode != 200 || response.Data == null)
            {
                return new SqlResponse<object>
                {
                    StatusCode = response.StatusCode,
                    Message = "Failed to get auth token.",
                    Data = null
                };
            }

            return response;
        }

        public async Task<EpicToken> GetEpicToken()
        {
            var response = new SqlResponse<object>();
            // Extract the token
            response = await GetValidatedToken();
            var result = response.Data as dynamic;
            EpicToken epicToken = result.res;
            return epicToken;
        }

    }
}
