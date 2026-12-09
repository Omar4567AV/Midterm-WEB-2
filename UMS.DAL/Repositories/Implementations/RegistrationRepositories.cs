using Microsoft.EntityFrameworkCore;
using UMS.DAL.Data;
using UMS.DAL.Models;
using UMS.DAL.Repositories.Interfaces;

namespace UMS.DAL.Repositories.Implementations
{
    public class RegistrationRepositories : IRegistrationRepositories
    {
        private readonly AppDbContext _context;

        public RegistrationRepositories(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> StudentExistsAsync(int studentId)
        {
            return await _context.Students.AnyAsync(s => s.Id == studentId);
        }

        public async Task<bool> CourseExistsAsync(int courseId)
        {
            return await _context.Courses.AnyAsync(c => c.Id == courseId);
        }

        public async Task<bool> SemesterExistsAsync(int semesterId)
        {
            return await _context.Set<SemesterEntity>().AnyAsync(s => s.Id == semesterId);
        }

        public async Task<bool> IsAlreadyRegisteredAsync(int studentId, int courseId, int semesterId)
        {
            return await _context.Enrollments.AnyAsync(r =>
                r.StudentId == studentId &&
                r.CourseId == courseId &&
                r.SemesterId == semesterId);
        }

        public async Task AddAsync(RegistrationEntity registration)
        {
            await _context.Enrollments.AddAsync(registration);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<RegistrationEntity>> GetByStudentAsync(int studentId)
        {
            return await _context.Enrollments
                .Where(r => r.StudentId == studentId)
                .ToListAsync();
        }
    }
}
