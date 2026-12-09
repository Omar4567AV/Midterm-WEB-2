using System.ComponentModel.DataAnnotations;

namespace UMS.BILL.DTO
{
    public class DtoRegistrionRequest
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public int SemesterId { get; set; }
    }
}
