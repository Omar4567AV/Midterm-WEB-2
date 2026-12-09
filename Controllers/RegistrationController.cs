using Microsoft.AspNetCore.Mvc;
using UMS.BILL.DTO;
using UMS.BILL.Services;

namespace UMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegestrionService _registrationService;

        public RegistrationController(IRegestrionService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] DtoRegistrionRequest dto)
        {
            try
            {
                var result = await _registrationService.RegisterAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("student/{studentId:int}")]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            var registrations = await _registrationService.GetByStudentAsync(studentId);
            return Ok(registrations);
        }
    }
}
