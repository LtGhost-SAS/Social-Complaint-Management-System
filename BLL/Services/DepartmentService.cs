
using AutoMapper;
using CCMS.BLL.DTOs;
using CCMS.BLL.Interfaces;
using CCMS.DAL.Interfaces;
using CCMS.DAL.Models;

namespace CCMS.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IRepository<Department> _departmentRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Complaint> _complaintRepository;
        private readonly IMapper _mapper;

        public DepartmentService(
            IRepository<Department> departmentRepository,
            IRepository<User> userRepository,
            IRepository<Complaint> complaintRepository,
            IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _userRepository = userRepository;
            _complaintRepository = complaintRepository;
            _mapper = mapper;
        }

        public List<DepartmentDTO> GetAllDepartments()
        {
            List<Department> departments = _departmentRepository.GetAll();
            return _mapper.Map<List<DepartmentDTO>>(departments);
        }

        public DepartmentDTO? GetDepartmentById(int id)
        {
            Department? department = _departmentRepository.GetById(id);

            if (department == null)
                return null;

            return _mapper.Map<DepartmentDTO>(department);
        }

        public void AddDepartment(DepartmentCreateDTO departmentDTO)
        {
            Department department = _mapper.Map<Department>(departmentDTO);

            _departmentRepository.Add(department);
            _departmentRepository.Save();
        }

        public void UpdateDepartment(int id, DepartmentUpdateDTO departmentDTO)
        {
            Department? department = _departmentRepository.GetById(id);

            if (department != null)
            {
                _mapper.Map(departmentDTO, department);

                _departmentRepository.Update(department);
                _departmentRepository.Save();
            }
        }

        public void DeleteDepartment(int id)
        {
            Department? department = _departmentRepository.GetById(id);

            if (department == null)
                throw new InvalidOperationException("Department not found.");

            bool hasUsers = _userRepository.GetAll()
                .Any(u => u.DepartmentId == id);

            if (hasUsers)
                throw new InvalidOperationException(
                    "Cannot delete this department because users are assigned to it.");

            bool hasComplaints = _complaintRepository.GetAll()
                .Any(c => c.DepartmentId == id);

            if (hasComplaints)
                throw new InvalidOperationException(
                    "Cannot delete this department because complaints are assigned to it.");

            _departmentRepository.Delete(department);
            _departmentRepository.Save();
        }
    }
}
