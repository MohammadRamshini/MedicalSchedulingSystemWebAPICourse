using Microsoft.AspNetCore.Mvc;
using MS.Application.Contracts.Appoinment;

namespace MS.WebAPI.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpPost]
        public async Task<IActionResult> BookAppointment([FromBody] AppointmentCreateModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _appointmentService.BookAppointmentAsync(model);
            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> ChangeAppointmentDate([FromBody] AppointmentChangeModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _appointmentService.ChangeAppointmentDateAsync(model);
            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpPut("{appointmentId}")]
        public async Task<IActionResult> CancelAppointment(int appointmentId)
        {
            var result = await _appointmentService.CancelAppointmentAsync(appointmentId);
            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpPut("{appointmentId}")]
        public async Task<IActionResult> UsedAppointment(int appointmentId)
        {
            var result = await _appointmentService.UsedAppointmentAsync(appointmentId);
            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpGet("{patientId}")]
        public async Task<IActionResult> GetAppointmentsByPatient(int patientId)
        {
            var result = await _appointmentService.GetAppointmentsByPatientAsync(patientId);
            if (result is null) return NotFound();
            else
                return Ok(result);
        }
    }
}
