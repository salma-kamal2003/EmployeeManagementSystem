using AutoMapper;
using Demo.BLL.Dtos.Department;
using Demo.Pl.ViewModels.Departments;

namespace Demo.Pl.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<DepartmentDetailsDto, DepartmentViewModel>();

            CreateMap<DepartmentViewModel, UpdatedDepartmentDto>();

            CreateMap<DepartmentViewModel, CreatedDepartmentDto>();

        }
    }
}
