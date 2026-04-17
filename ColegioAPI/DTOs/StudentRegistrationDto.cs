using System.ComponentModel.DataAnnotations;

namespace ColegioAPI.DTOs
{
    public class StudentRegistrationDto
    {
        [Required]
        public required string Name { get; set; }
        
        [Required]
        public DateTime DateOfBirth { get; set; }
        
        [Required, EmailAddress]
        public required string Email { get; set; }
        
        [Required]
        public List<int> CourseIds { get; set; } = new();
    }
}