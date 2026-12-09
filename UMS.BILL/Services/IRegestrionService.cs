using UMS.BILL.DTO;

namespace UMS.BILL.Services
{
    public interface IRegestrionService
    {
        Task<DtoRegistrionRespons> RegisterAsync(DtoRegistrionRequest dto);
        Task<IEnumerable<DtoRegistrionRespons>> GetByStudentAsync(int studentId);
    }
}
