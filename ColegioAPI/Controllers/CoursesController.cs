using Microsoft.AspNetCore.Mvc;
using ColegioAPI.Services;
using ColegioAPI.DTOs;

namespace ColegioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: api/Courses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseResponseDto>>> GetCourses()
        {
            try
            {
                var courses = await _courseService.GetAllCoursesAsync();
                return Ok(courses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }

        // GET: api/Courses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseResponseDto>> GetCourse(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null)
            {
                return NotFound(new { message = $"No se encontró un curso con el ID {id}." });
            }
            return Ok(course);
        }

        // POST: api/Courses
        [HttpPost]
        public async Task<ActionResult<CourseResponseDto>> CreateCourse(CourseCreateDto courseDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var createdCourse = await _courseService.CreateCourseAsync(courseDto);
                return CreatedAtAction(nameof(GetCourse), new { id = createdCourse.Id }, createdCourse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear el curso", details = ex.Message });
            }
        }

        // PUT: api/Courses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, CourseUpdateDto courseDto)
        {
            if (id != courseDto.Id)
            {
                return BadRequest(new { message = "El ID de la URL no coincide con el ID del cuerpo de la petición." });
            }

            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _courseService.UpdateCourseAsync(id, courseDto);
                if (!result)
                {
                    return NotFound(new { message = $"No se encontró un curso con el ID {id} para actualizar." });
                }
                return NoContent(); // 204 No Content es el estándar para actualizaciones exitosas
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el curso", details = ex.Message });
            }
        }
    }
}