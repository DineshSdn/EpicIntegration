using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POC_EpicConnect.DTO;
using POC_EpicConnect.Models;
using POC_EpicConnect.Services;

namespace POC_EpicConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConditionController : ControllerBase
    {
        private readonly ConditionService _conditionService;

        public ConditionController(ConditionService conditionService)
        {
            _conditionService = conditionService;
        }

        //// POST api/Patient/CreatePatient
        //[HttpPost("CreateCondition")]
        //public async Task<IActionResult> CreateCondition(ConditionInputModel conditionInputModel)
        //{
        //    ConditionModel conditionModel = ConditionModelMapper.ToRequest(conditionInputModel);
        //    var response = await _conditionService.CreateCondition(conditionModel);
        //    return Ok(response);
        //}

        [HttpGet("{conditionId}")]
        public async Task<IActionResult> GetPatientConditions(string conditionId)
        {
            var result = await _conditionService.GetPatientConditionsByPatientId(conditionId);

            if (result.StatusCode == 200)
                return Ok(result);

            return StatusCode(result.StatusCode, result);
        }

    }
}
