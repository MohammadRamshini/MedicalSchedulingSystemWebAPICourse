using Microsoft.AspNetCore.Mvc;
using MS.Application.Contracts.Doctor;

namespace MS.WebAPI.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DoctorCreateModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _doctorService.CreateAsync(model);
            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        /// <summary>
        /// Get an doctor by id 
        /// </summary>
        /// <param name="id"> The id of the doctor you want to get </param>
        /// <returns>An Doctor with id,fullname, specialty, medicalSystemNumber</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _doctorService.GetDoctorByIdAsync(id);
            if (result is null)
                return NotFound();
            else
                return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DoctorUpdateModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _doctorService.UpdateAsync(model);
            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }
    }
}
