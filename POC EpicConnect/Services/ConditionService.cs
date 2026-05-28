using POC_EpicConnect.DTO;
using POC_EpicConnect.Model;
using POC_EpicConnect.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace POC_EpicConnect.Services
{
    public class ConditionService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        //private readonly IConfiguration _configuration;
        private string? _clientId;
        private string? _tokenURL;
        private Authentication _authentication;
        public ConditionService(IHttpClientFactory httpClientFactory, Authentication authentication)
        {
            _httpClientFactory = httpClientFactory;
            _authentication = authentication;
        }
        //public async Task<SqlResponse> CreateCondition(ConditionModel patient)
        //{
        //    var response = new SqlResponse();
        //    try
        //    {
        //        EpicToken epicToken = await _authentication.GetEpicToken();
        //        // Serialize to JSON
        //        string json = System.Text.Json.JsonSerializer.Serialize(patient, new System.Text.Json.JsonSerializerOptions
        //        {
        //            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        //        });

        //        // Call Epic FHIR API
        //        using (var httpClient = _httpClientFactory.CreateClient(UrlConstant.EpicAPIClient))
        //        {
        //            httpClient.DefaultRequestHeaders.Authorization =
        //                new AuthenticationHeaderValue(epicToken.token_type, epicToken.access_token);
        //            httpClient.DefaultRequestHeaders.Accept.Add(
        //                new MediaTypeWithQualityHeaderValue(UrlConstant.EpicHeaderMediaType));

        //            var content = new StringContent(json);
        //            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //            using (var httpResponseMessage = await httpClient.PostAsync("api/FHIR/STU3/Condition", content))
        //            {
        //                string location = httpResponseMessage.Headers.Location?.ToString();

        //                response.StatusCode = (int)httpResponseMessage.StatusCode;
        //                response.Message = "Patient Condition Added successfully.";
        //                response.Data = location; // St

        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Message = $"An error occurred: {ex.Message}";
        //    }

        //    return response;
        //}

        public async Task<SqlResponse<object>> GetPatientConditionsByPatientId(string conditionId)
        {
            var response = new SqlResponse<object>();
            try
            {
                // 🔹 Get Epic OAuth token
                EpicToken epicToken = await _authentication.GetEpicToken();

                using (var httpClient = _httpClientFactory.CreateClient(UrlConstant.EpicAPIClient))
                {
                    httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue(epicToken.token_type, epicToken.access_token);
                    httpClient.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue(UrlConstant.EpicHeaderMediaType));

                    // 🔹 Epic FHIR STU3 Condition endpoint
                    using (var httpResponseMessage = await httpClient.GetAsync($"api/FHIR/STU3/Condition/{conditionId}"))
                    {
                        string jsonResponse = await httpResponseMessage.Content.ReadAsStringAsync();

                        response.StatusCode = (int)httpResponseMessage.StatusCode;
                        response.Message = httpResponseMessage.IsSuccessStatusCode
                            ? "Condition(s) retrieved successfully."
                            : "Failed to retrieve condition(s).";

                        if (httpResponseMessage.IsSuccessStatusCode)
                        {
                            using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
                            {
                                var root = doc.RootElement;

                                var conditions = new List<ConditionDto>();

                                if (root.TryGetProperty("entry", out var entries))
                                {
                                    foreach (var entry in entries.EnumerateArray())
                                    {
                                        var resource = entry.GetProperty("resource");

                                        var condition = new ConditionDto
                                        {
                                            ConditionId = resource.TryGetProperty("id", out var cid) ? cid.GetString() : null,
                                            ClinicalStatus = resource.TryGetProperty("clinicalStatus", out var cs) ? cs.GetString() : null,
                                            VerificationStatus = resource.TryGetProperty("verificationStatus", out var vs) ? vs.GetString() : null,
                                            Code = resource.TryGetProperty("code", out var code) && code.TryGetProperty("text", out var ctext) ? ctext.GetString() : null,
                                            OnsetDate = resource.TryGetProperty("onsetDateTime", out var onset) ? onset.GetString() : null,
                                            Severity = resource.TryGetProperty("severity", out var sev) && sev.TryGetProperty("text", out var sevtext) ? sevtext.GetString() : null,
                                            Note = resource.TryGetProperty("note", out var notes) && notes.GetArrayLength() > 0
                                                ? notes[0].GetProperty("text").GetString()
                                                : null,
                                            SubjectId = resource.TryGetProperty("subject", out var subj) && subj.TryGetProperty("reference", out var refId)
                                                ? refId.GetString()
                                                : null
                                        };

                                        conditions.Add(condition);
                                    }
                                }

                                response.Data = conditions;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Message = $"An error occurred: {ex.Message}";
            }

            return response;
        }


    }
}
