using UMS.DAL.Models;

namespace UMS.DAL.Repositories.Interfaces
{
    public interface IRegistrationRepositories
    {
        Task<bool> StudentExistsAsync(int studentId);
        Task<bool> CourseExistsAsync(int courseId);
        Task<bool> SemesterExistsAsync(int semesterId);
        Task<bool> IsAlreadyRegisteredAsync(int studentId, int courseId, int semesterId);
        Task AddAsync(RegistrationEntity registration);
        Task SaveChangesAsync();
        Task<IEnumerable<RegistrationEntity>> GetByStudentAsync(int studentId);
    }
}
