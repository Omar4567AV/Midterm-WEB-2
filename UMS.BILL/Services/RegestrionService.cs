using UMS.BILL.DTO;
using UMS.DAL.Models;
using UMS.DAL.Repositories.Interfaces;

namespace UMS.BILL.Services
{
    public class RegestrionService : IRegestrionService
    {
        private readonly IRegistrationRepositories _repository;

        public RegestrionService(IRegistrationRepositories repository)
        {
            _repository = repository;
        }

        public async Task<DtoRegistrionRespons> RegisterAsync(DtoRegistrionRequest dto)
        {
            if (!await _repository.StudentExistsAsync(dto.StudentId))
                throw new Exception("Student does not exist.");

            if (!await _repository.CourseExistsAsync(dto.CourseId))
                throw new Exception("Course does not exist.");

            if (!await _repository.SemesterExistsAsync(dto.SemesterId))
                throw new Exception("Semester does not exist.");

            if (await _repository.IsAlreadyRegisteredAsync(
                dto.StudentId,
                dto.CourseId,
                dto.SemesterId))
            {
                throw new Exception(
                    "Student is already registered for this course in this semester.");
            }

            var registration = new RegistrationEntity
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                SemesterId = dto.SemesterId,
                CreatedDate = DateTime.UtcNow
            };

            await _repository.AddAsync(registration);
            await _repository.SaveChangesAsync();

            return new DtoRegistrionRespons
            {
                Id = registration.Id,
                StudentId = registration.StudentId,
                CourseId = registration.CourseId,
                SemesterId = registration.SemesterId,
                RegistrationDate = registration.CreatedDate
            };
        }

        public async Task<IEnumerable<DtoRegistrionRespons>> GetByStudentAsync(int studentId)
        {
            var registrations = await _repository.GetByStudentAsync(studentId);

            return registrations.Select(r => new DtoRegistrionRespons
            {
                Id = r.Id,
                StudentId = r.StudentId,
                CourseId = r.CourseId,
                SemesterId = r.SemesterId,
                RegistrationDate = r.CreatedDate
            });
        }
    }
}