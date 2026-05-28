using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POC_EpicConnect.DTO;
using POC_EpicConnect.Mappers;
using POC_EpicConnect.Services;

namespace POC_EpicConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VitalController : ControllerBase
    {
        private readonly PatientService _patientService;

        public VitalController(PatientService patientService)
        {
            _patientService = patientService;

        }


        [HttpPost("AddPatientVitals")]
        public async Task<IActionResult> CreatePatient([FromBody] ObservationInputDto observationInputDto)
        {
            if (observationInputDto == null)
                return BadRequest("Invalid patient data.");
            //var observationRequest = ObservationMapper.MapToFhirPatient(observationInputDto);
            return Ok();
        }
    }
}
