using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ColegioAPI.Models
{
    [Table("Courses")]
    public class Course
    {
        [Key]
        public int Id { get; set; }

        public required string Name { get; set; }
        
        public int Credit { get; set; }
        
        public string? Description { get; set; }
    }
}