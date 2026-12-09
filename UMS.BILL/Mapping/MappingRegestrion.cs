using AutoMapper;
using UMS.BILL.DTO;
using UMS.DAL.Models;

namespace UMS.BILL.Mapping
{
    public class MappingRegestrion : Profile
    {
        public MappingRegestrion()
        {
            CreateMap<RegistrationEntity, DtoRegistrionRespons>()
                .ForMember(dest => dest.RegistrationDate, opt => opt.MapFrom(src => src.CreatedDate));

            CreateMap<DtoRegistrionRequest, RegistrationEntity>();
        }
    }
}
