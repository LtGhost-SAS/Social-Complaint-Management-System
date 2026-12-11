using AutoMapper;
using CCMS.BLL.DTOs;
using CCMS.DAL.Models;

namespace CCMS.BLL.Mapping
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile()
        {
            CreateMap<Department, DepartmentDTO>();

            CreateMap<DepartmentCreateDTO, Department>();

            CreateMap<DepartmentUpdateDTO, Department>();
        }
    }
}