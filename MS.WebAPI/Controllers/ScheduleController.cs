using Microsoft.AspNetCore.Mvc;
using MS.Application.Contracts.Schedule;

namespace MS.WebAPI.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;

        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ScheduleCreateModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _scheduleService.CreateAsync(model);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ScheduleUpdateModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _scheduleService.UpdateAsync(model);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("{doctorId}")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var result = await _scheduleService.GetSchedulesByDoctorIdAsync(doctorId);
            if (result is not null)
                return Ok(result);
            else
                return NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetDoctorWorkingHoursForSpecificDate([FromQuery] int doctorId, [FromQuery] DateOnly date)
        {
            var result = await _scheduleService.GetDoctorWorkingHoursForSpecificDateAsync(doctorId, date);
            if (result is not null)
                return Ok(result);
            else
                return NotFound();
        }
    }
}
