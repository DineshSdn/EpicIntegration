using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POC_EpicConnect.DTO;
using POC_EpicConnect.Mappers;
using POC_EpicConnect.Models;
using POC_EpicConnect.Services;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace POC_EpicConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly PatientService _patientService;

        public PatientController(PatientService patientService)
        {
            _patientService = patientService;
        }

        // POST api/Patient/CreatePatient
        //[HttpPost("CreatePatient")]
        //public async Task<IActionResult> CreatePatient(PatientInputModel patientInputModel)
        //{
        //    var patientRequest = PatientMapper.ToRequest(patientInputModel);
        //    var response = await _patientService.CreatePatient(patientRequest);
        //    return Ok(response);
        //}

        [HttpPost("CreatePatient")]
        public async Task<IActionResult> CreatePatient([FromBody] PatientRegistrationDto patientInputModel)
        {
            if (patientInputModel == null)
                return BadRequest("Invalid patient data.");
            var patientRequest = PatientMapper.MapToFhirPatient(patientInputModel);
            var response = await _patientService.CreatePatient(patientRequest);
            return Ok(response);
        }


        // GET api/Patient/ReadPatient/{id}
        [HttpGet("ReadPatient/{id}")]
        public async Task<IActionResult> ReadPatient(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Patient ID is required.");
            }

            var response = await _patientService.ReadPatient(id);

            if (response.StatusCode >= 200 && response.StatusCode < 300)
            {
                return Ok(response); // patient details JSON
            }
            else
            {
                return StatusCode(response.StatusCode, response.Message);
            }
        }

        // Controllers/PatientController.cs
        [HttpGet("search")]
        public async Task<IActionResult> SearchPatients(
            [FromQuery] string? family,
            [FromQuery] string? given,
            [FromQuery] string? birthdate,
            [FromQuery] string? gender,
            [FromQuery] string? address,
            [FromQuery(Name = "address-city")] string? city,
            [FromQuery(Name = "address-state")] string? state,
            [FromQuery(Name = "address-postalcode")] string? postal,
            [FromQuery] string? telecom)
        {
            var result = await _patientService.SearchPatientsAsync(family, given, birthdate, gender, address, city, state, postal, telecom);
            return StatusCode(result.StatusCode, result);
        }


        //[HttpGet("GetPatientList")]
        //public async Task<IActionResult> GetPatientList()
        //{
        //    var response = await _patientService.GetAllPatients();
        //    if (response.StatusCode >= 200 && response.StatusCode < 300)
        //        return Ok(response);
        //    else
        //        return StatusCode(response.StatusCode, response.Message);
        //}
    }
}
