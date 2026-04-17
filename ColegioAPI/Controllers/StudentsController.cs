using Microsoft.AspNetCore.Mvc;
using ColegioAPI.DTOs;
using ColegioAPI.Services;

namespace ColegioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterStudent([FromBody] StudentRegistrationDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await _studentService.RegisterStudentWithCoursesAsync(dto);

            if (success)
            {
                return Ok(new { message = "Estudiante y cursos registrados correctamente mediante transacción." });
            }

            return StatusCode(500, new { message = "Error interno: La transacción fue revertida por un problema en los datos." });
        }
    }
}