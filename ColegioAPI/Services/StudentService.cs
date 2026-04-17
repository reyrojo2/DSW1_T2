using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ColegioAPI.Data;
using ColegioAPI.DTOs;

namespace ColegioAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> RegisterStudentWithCoursesAsync(StudentRegistrationDto dto)
        {
            // Convertir la lista [1, 2] a un string "1,2" para el SP
            string courseIdsString = string.Join(",", dto.CourseIds);

            // Crear los parámetros SQL
            var nameParam = new SqlParameter("@Name", dto.Name);
            var dobParam = new SqlParameter("@DateOfBirth", dto.DateOfBirth);
            var emailParam = new SqlParameter("@Email", dto.Email);
            var coursesParam = new SqlParameter("@CourseIds", courseIdsString);

            try
            {
                // Ejecutar el procedimiento almacenado
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC spu_RegisterStudentWithCourses @Name, @DateOfBirth, @Email, @CourseIds",
                    nameParam, dobParam, emailParam, coursesParam);

                return true;
            }
            catch (Exception ex)
            {
                // Si el SP hizo ROLLBACK, caerá aquí. Puedes usar 'ex.Message' para ver el error de SQL.
                Console.WriteLine($"Error en transacción: {ex.Message}");
                return false;
            }
        }
    }
}