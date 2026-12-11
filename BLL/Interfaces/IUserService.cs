using CCMS.BLL.DTOs;

namespace CCMS.BLL.Interfaces
{
    public interface IUserService
    {
        void Register(UserRegisterDTO userDTO);

        UserDTO? Login(UserLoginDTO userDTO);

        void RegisterStaff(UserRegisterDTO userDTO, int departmentId);

        void RegisterManager(UserRegisterDTO userDTO, int departmentId);
        
        List<StaffListDTO> GetStaffByDepartment(int departmentId);
    }
}