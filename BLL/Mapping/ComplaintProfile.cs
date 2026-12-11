using AutoMapper;
using CCMS.BLL.DTOs;
using CCMS.DAL.Models;

namespace CCMS.BLL.Mapping
{
    public class ComplaintProfile : Profile
    {
        public ComplaintProfile()
        {
            CreateMap<ComplaintCreateDTO, Complaint>();

            CreateMap<ComplaintUpdateDTO, Complaint>();

            CreateMap<Complaint, ComplaintDTO>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.User.FullName))

                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.CategoryName))

                .ForMember(dest => dest.DepartmentName,
                    opt => opt.MapFrom(src => src.Department.DepartmentName))

                .ForMember(dest => dest.AssignedStaffName,
                    opt => opt.MapFrom(src => src.AssignedStaff != null
                        ? src.AssignedStaff.FullName
                        : null));
        }
    }
}