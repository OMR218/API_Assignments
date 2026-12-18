using API_Assignments.DTOs.Clinics;
using API_Assignments.Entities;
using AutoMapper;

namespace API_Assignments.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>();

            CreateMap<CreateClinicDto, Clinic>();

            CreateMap<UpdateClinicDto, Clinic>();
        }
    }
}
