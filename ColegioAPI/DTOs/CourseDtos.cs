using System.ComponentModel.DataAnnotations;

namespace ColegioAPI.DTOs
{
    // DTO para devolver datos al cliente
    public class CourseResponseDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int Credit { get; set; }
        public string? Description { get; set; }
    }

    // DTO para recibir datos al crear (no incluye ID)
    public class CourseCreateDto
    {
        [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        public required string Name { get; set; }

        [Range(1, 10, ErrorMessage = "Los créditos deben estar entre 1 y 10.")]
        public int Credit { get; set; }

        [StringLength(255)]
        public string? Description { get; set; }
    }

    // DTO para recibir datos al actualizar
    public class CourseUpdateDto : CourseCreateDto
    {
        [Required(ErrorMessage = "El ID es obligatorio para actualizar.")]
        public int Id { get; set; }
    }
}