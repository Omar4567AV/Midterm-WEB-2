using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using UMS.BILL.DTO;
using UMS.DAL.Models;

namespace UMS.BILL.Mapping
{
  public class MappingRegestrion: Profile
    {
        public MappingRegestrion()
        {
            CreateMap<RegistrationEntity, DtoRegistrionRespons>();
            CreateMap<DtoRegistrionRequest, RegistrationEntity>();
        }
    }
}
