using ColegioAPI.DTOs;

namespace ColegioAPI.Services
{
    public interface IStudentService
    {
        Task<bool> RegisterStudentWithCoursesAsync(StudentRegistrationDto dto);
    }
}