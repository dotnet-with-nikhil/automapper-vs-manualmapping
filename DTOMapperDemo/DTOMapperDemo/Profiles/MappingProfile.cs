using AutoMapper;
using DTOMapperDemo.DTOs;
using DTOMapperDemo.Models;

namespace DTOMapperDemo.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>()

                .ForMember(

                    dest => dest.DepartmentName,

                    opt => opt.MapFrom(src =>
                    src.Department.DepartmentName)

                );
        }
    }
}
