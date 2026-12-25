using CourseWork.Application.Services;
using CourseWork.Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CourseWork.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeasurementsController : ControllerBase
    {
        private readonly MeasurementService _service;

        public MeasurementsController(MeasurementService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? deviceId = null)
        {
            var measurements = await _service.GetAllAsync(deviceId);
            return Ok(measurements);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            NoiseMeasurementInputDto input)
        {
            try
            {
                var measurement = await _service.AddAsync(input);
                return Ok(measurement);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}