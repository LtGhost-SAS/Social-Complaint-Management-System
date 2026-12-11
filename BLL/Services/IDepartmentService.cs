using CCMS.BLL.DTOs;

namespace CCMS.BLL.Interfaces
{
    public interface IDepartmentService
    {
        List<DepartmentDTO> GetAllDepartments();
        DepartmentDTO? GetDepartmentById(int id);
        void AddDepartment(DepartmentCreateDTO departmentDTO);
        void UpdateDepartment(int id, DepartmentUpdateDTO departmentDTO);
        void DeleteDepartment(int id);
    }
}