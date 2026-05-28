using POC_EpicConnect.Model;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Xml.Linq;
using POC_EpicConnect.Models;
using POC_EpicConnect.DTO;
using System.Text.Json;
using Newtonsoft.Json;
using POC_EpicConnect.Mappers;

namespace POC_EpicConnect.Services
{
    public class PatientService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        //private readonly IConfiguration _configuration;
        private string? _clientId;
        private string? _tokenURL;
        private Authentication _authentication;
        public PatientService(IHttpClientFactory httpClientFactory, Authentication authentication)
        {
            _httpClientFactory = httpClientFactory;
            _authentication = authentication;
        }
        public async Task<SqlResponse<object>> CreatePatient(Patient patient)
        {
            var response = new SqlResponse<object>();
            try
            {
                EpicToken epicToken = await _authentication.GetEpicToken();
                string json = System.Text.Json.JsonSerializer.Serialize(patient, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                });

                using (var httpClient = _httpClientFactory.CreateClient(UrlConstant.EpicAPIClient))
                {
                    httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue(epicToken.token_type, epicToken.access_token);
                    httpClient.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue(UrlConstant.EpicHeaderMediaType));

                    var content = new StringContent(json);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                    using (var httpResponseMessage = await httpClient.PostAsync("api/FHIR/R4/Patient", content))
                    {
                        string location = httpResponseMessage.Headers.Location?.ToString();

                        response.StatusCode = (int)httpResponseMessage.StatusCode;
                        response.Message = "Patient created successfully.";
                        response.Data = location; // St

                    }
                }
            }
            catch (Exception ex)
            {
                response.Message = $"An error occurred: {ex.Message}";
            }

            return response;
        }
        public async Task<SqlResponse<object>> ReadPatient(string patientId)
        {
            var response = new SqlResponse<object>();
            try
            {
                EpicToken epicToken = await _authentication.GetEpicToken();

                using (var httpClient = _httpClientFactory.CreateClient(UrlConstant.EpicAPIClient))
                {
                    httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue(epicToken.token_type, epicToken.access_token);
                    httpClient.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue(UrlConstant.EpicHeaderMediaType));

                    using (var httpResponseMessage = await httpClient.GetAsync($"api/FHIR/STU3/Patient/{patientId}"))
                    {
                        string jsonResponse = await httpResponseMessage.Content.ReadAsStringAsync();

                        response.StatusCode = (int)httpResponseMessage.StatusCode;
                        response.Message = httpResponseMessage.IsSuccessStatusCode
                            ? "Patient retrieved successfully."
                            : "Failed to retrieve patient.";

                        if (httpResponseMessage.IsSuccessStatusCode)
                        {
                            using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
                            {
                                var root = doc.RootElement;

                                // Extract first name / last name
                                var firstName = root.TryGetProperty("name", out var names) && names.GetArrayLength() > 0
                                    ? names[0].TryGetProperty("given", out var givenArray) && givenArray.GetArrayLength() > 0
                                        ? givenArray[0].GetString()
                                        : null
                                    : null;

                                var lastName = root.TryGetProperty("name", out var nameArray) && nameArray.GetArrayLength() > 0
                                    ? nameArray[0].TryGetProperty("family", out var family) ? family.GetString() : null
                                    : null;

                                // Phone and Email
                                string phone = null, email = null;
                                if (root.TryGetProperty("telecom", out var telecoms))
                                {
                                    foreach (var t in telecoms.EnumerateArray())
                                    {
                                        var system = t.TryGetProperty("system", out var s) ? s.GetString() : null;
                                        var value = t.TryGetProperty("value", out var v) ? v.GetString() : null;
                                        if (system == "phone") phone = value;
                                        if (system == "email") email = value;
                                    }
                                }

                                // Address
                                string street = null, city = null, state = null, zip = null;
                                if (root.TryGetProperty("address", out var addresses) && addresses.GetArrayLength() > 0)
                                {
                                    var addr = addresses[0];
                                    street = addr.TryGetProperty("line", out var lineArr) && lineArr.GetArrayLength() > 0
                                        ? lineArr[0].GetString()
                                        : null;
                                    city = addr.TryGetProperty("city", out var c) ? c.GetString() : null;
                                    state = addr.TryGetProperty("state", out var st) ? st.GetString() : null;
                                    zip = addr.TryGetProperty("postalCode", out var z) ? z.GetString() : null;
                                }

                                var patient = new PatientSimpleViewModel
                                {
                                    PatientId = root.GetProperty("id").GetString(),
                                    FirstName = firstName,
                                    LastName = lastName,
                                    DateOfBirth = root.TryGetProperty("birthDate", out var dob) ? dob.GetString() : null,
                                    Gender = root.TryGetProperty("gender", out var g) ? g.GetString() : null,
                                    PhoneNumber = phone,
                                    EmailAddress = email,
                                    StreetAddress = street,
                                    City = city,
                                    State = state,
                                    ZipCode = zip
                                };

                                response.Data = patient;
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


 public async Task<SqlResponse<object>> SearchPatientsAsync(
     string? family = null,
     string? given = null,
     string? birthdate = null,
     string? gender = null,
     string? address = null,
     string? city = null,
     string? state = null,
     string? postal = null,
     string? telecom = null)
        {
            var response = new SqlResponse<object>();
            var patients = new List<PatientSimpleViewModel>(); // Declare OUTSIDE

            try
            {
                // 1. Get Epic OAuth token
                EpicToken epicToken = await _authentication.GetEpicToken();

                using (var httpClient = _httpClientFactory.CreateClient(UrlConstant.EpicAPIClient))
                {
                    httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue(epicToken.token_type, epicToken.access_token);
                    httpClient.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue(UrlConstant.EpicHeaderMediaType));

                    // 2. Build query params
                    var queryParams = new List<string>();
                    if (!string.IsNullOrEmpty(family)) queryParams.Add($"family={Uri.EscapeDataString(family)}");
                    if (!string.IsNullOrEmpty(given)) queryParams.Add($"given={Uri.EscapeDataString(given)}");
                    if (!string.IsNullOrEmpty(birthdate)) queryParams.Add($"birthdate={birthdate}");
                    if (!string.IsNullOrEmpty(gender)) queryParams.Add($"gender={gender}");
                    if (!string.IsNullOrEmpty(address)) queryParams.Add($"address={Uri.EscapeDataString(address)}");
                    if (!string.IsNullOrEmpty(city)) queryParams.Add($"address-city={Uri.EscapeDataString(city)}");
                    if (!string.IsNullOrEmpty(state)) queryParams.Add($"address-state={Uri.EscapeDataString(state)}");
                    if (!string.IsNullOrEmpty(postal)) queryParams.Add($"address-postalcode={postal}");
                    if (!string.IsNullOrEmpty(telecom)) queryParams.Add($"telecom={telecom}");

                    string url = $"api/FHIR/R4/Patient?{string.Join("&", queryParams)}";

                    // 3. Call Epic FHIR Patient API
                    using (var httpResponseMessage = await httpClient.GetAsync(url))
                    {
                        if (!httpResponseMessage.IsSuccessStatusCode)
                        {
                            response.StatusCode = (int)httpResponseMessage.StatusCode;
                            response.Message = $"Failed to fetch patients. Status code: {httpResponseMessage.StatusCode}";
                            return response;
                        }

                        string resp = await httpResponseMessage.Content.ReadAsStringAsync();

                        using (JsonDocument doc = JsonDocument.Parse(resp))
                        {
                            var root = doc.RootElement;

                            // Check for FHIR "entry"
                            if (root.TryGetProperty("entry", out JsonElement entries))
                            {
                                foreach (var entry in entries.EnumerateArray())
                                {
                                    if (!entry.TryGetProperty("resource", out JsonElement resource))
                                        continue;

                                    // Name
                                    string firstName = null, lastName = null;
                                    if (resource.TryGetProperty("name", out var names) && names.GetArrayLength() > 0)
                                    {
                                        var nameObj = names[0];
                                        if (nameObj.TryGetProperty("given", out var givenArray) && givenArray.GetArrayLength() > 0)
                                            firstName = givenArray[0].GetString();
                                        lastName = nameObj.TryGetProperty("family", out var familyName) ? familyName.GetString() : null;
                                    }

                                    // Phone & Email
                                    string phone = null, email = null;
                                    if (resource.TryGetProperty("telecom", out var telecoms))
                                    {
                                        foreach (var t in telecoms.EnumerateArray())
                                        {
                                            var systemType = t.TryGetProperty("system", out var s) ? s.GetString() : null;
                                            var valueStr = t.TryGetProperty("value", out var v) ? v.GetString() : null;
                                            if (systemType == "phone") phone = valueStr;
                                            if (systemType == "email") email = valueStr;
                                        }
                                    }

                                    // Address
                                    string streetAddr = null, cityName = null, stateName = null, zip = null;
                                    if (resource.TryGetProperty("address", out var addresses) && addresses.GetArrayLength() > 0)
                                    {
                                        var addr = addresses[0];
                                        streetAddr = addr.TryGetProperty("line", out var lineArr) && lineArr.GetArrayLength() > 0
                                            ? lineArr[0].GetString()
                                            : null;
                                        cityName = addr.TryGetProperty("city", out var c) ? c.GetString() : null;
                                        stateName = addr.TryGetProperty("state", out var st) ? st.GetString() : null;
                                        zip = addr.TryGetProperty("postalCode", out var z) ? z.GetString() : null;
                                    }

                                    // Add patient to list
                                    patients.Add(new PatientSimpleViewModel
                                    {
                                        PatientId = resource.GetProperty("id").GetString(),
                                        FirstName = firstName,
                                        LastName = lastName,
                                        DateOfBirth = resource.TryGetProperty("birthDate", out var dob) ? dob.GetString() : null,
                                        Gender = resource.TryGetProperty("gender", out var g) ? g.GetString() : null,
                                        PhoneNumber = phone,
                                        EmailAddress = email,
                                        StreetAddress = streetAddr,
                                        City = cityName,
                                        State = stateName,
                                        ZipCode = zip
                                    });
                                }
                            }
                        }
                    }
                }

                response.StatusCode = 200;
                response.Message = "Patients fetched successfully.";
                response.Data = patients; // Now in scope
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Message = $"An error occurred: {ex.Message}";
                response.Data = null;
            }

            return response;
        }



        //public async Task<SqlResponse> GetAllPatientsByFamilyName()
        //{
        //    string familyName = "Testfamily";
        //    var response = new SqlResponse();
        //    var allPatients = new List<PatientInputModel>();

        //    try
        //    {
        //        // Get Epic OAuth token
        //        EpicToken epicToken = await _authentication.GetEpicToken();

        //        using (var httpClient = _httpClientFactory.CreateClient(UrlConstant.EpicAPIClient))
        //        {
        //            httpClient.DefaultRequestHeaders.Authorization =
        //                new AuthenticationHeaderValue(epicToken.token_type, epicToken.access_token);
        //            httpClient.DefaultRequestHeaders.Accept.Add(
        //                new MediaTypeWithQualityHeaderValue(UrlConstant.EpicHeaderMediaType));

        //            // Epic Patient Search API by family name
        //            string url = $"api/FHIR/R4/Patient?family={Uri.EscapeDataString(familyName)}";

        //            using (var httpResponseMessage = await httpClient.GetAsync(url))
        //            {
        //                if (!httpResponseMessage.IsSuccessStatusCode)
        //                {
        //                    response.StatusCode = (int)httpResponseMessage.StatusCode;
        //                    response.Message = $"Failed to fetch patients. Status code: {httpResponseMessage.StatusCode}";
        //                    return response;
        //                }

        //                string resp = await httpResponseMessage.Content.ReadAsStringAsync();
        //                using (JsonDocument doc = JsonDocument.Parse(resp))
        //                {
        //                    var root = doc.RootElement;

        //                    // FHIR Bundle entry contains Patient resources
        //                    if (root.TryGetProperty("entry", out JsonElement entries))
        //                    {
        //                        foreach (var entry in entries.EnumerateArray())
        //                        {
        //                            if (entry.TryGetProperty("resource", out JsonElement resource))
        //                            {
        //                                //var patientDto = JsonSerializer.Deserialize<PatientInputModel>(resource.GetRawText());
        //                                //if (patientDto != null)
        //                                //{
        //                                //    allPatients.Add(patientDto);
        //                                //}
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        response.StatusCode = 200;
        //        response.Message = $"Patients with family name '{familyName}' fetched successfully.";
        //        response.Data = allPatients;
        //    }
        //    catch (Exception ex)
        //    {
        //        response.StatusCode = 500;
        //        response.Message = $"An error occurred: {ex.Message}";
        //    }

        //    return response;
        //}



        //public async Task<SqlResponse> GetAllPatients()
        //{
        //    string urn = "urn:oid:2.16.840.1.113883.4.1|000-00-0000";
        //    var response = new SqlResponse();
        //    var allPatients = new List<PatientInputModel>();

        //    try
        //    {
        //        EpicToken epicToken = await _authentication.GetEpicToken();

        //        using (var httpClient = _httpClientFactory.CreateClient(UrlConstant.EpicAPIClient))
        //        {
        //            httpClient.DefaultRequestHeaders.Authorization =
        //                new AuthenticationHeaderValue(epicToken.token_type, epicToken.access_token);
        //            httpClient.DefaultRequestHeaders.Accept.Add(
        //                new MediaTypeWithQualityHeaderValue(UrlConstant.EpicHeaderMediaType));

        //            using (var httpResponseMessage = await httpClient.GetAsync(String.Format(UrlConstant.GetPatientListSTU3, urn)))
        //            {
        //                if (!httpResponseMessage.IsSuccessStatusCode)
        //                {
        //                    response.StatusCode = (int)httpResponseMessage.StatusCode;
        //                    response.Message = $"Failed to fetch patients. Status code: {httpResponseMessage.StatusCode}";
        //                    return response;
        //                }

        //                string resp = await httpResponseMessage.Content.ReadAsStringAsync();
        //                using (JsonDocument doc = JsonDocument.Parse(resp))
        //                {
        //                    var root = doc.RootElement;

        //                    // FHIR List contains "entry" array, each with an "item" pointing to a Patient reference
        //                    if (root.TryGetProperty("entry", out JsonElement entries))
        //                    {
        //                        foreach (var entry in entries.EnumerateArray())
        //                        {
        //                            if (entry.TryGetProperty("item", out JsonElement item))
        //                            {
        //                                string patientRef = item.GetProperty("reference").GetString(); // e.g., "Patient/{id}"
        //                                string patientId = patientRef.Split('/').Last();

        //                                // Call your existing ReadPatient() to fetch individual patient details
        //                                var patientResp = await ReadPatient(patientId);
        //                                if (patientResp.Data is PatientInputModel patientDto)
        //                                {
        //                                    allPatients.Add(patientDto);
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        response.StatusCode = 200;
        //        response.Message = "Patient list fetched successfully.";
        //        response.Data = allPatients;
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Message = $"An error occurred: {ex.Message}";
        //    }

        //    return response;
        //}


    }
}
