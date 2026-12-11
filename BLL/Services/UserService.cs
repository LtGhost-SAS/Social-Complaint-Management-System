
using CCMS.BLL.DTOs;
using CCMS.BLL.Interfaces;
using CCMS.DAL.Interfaces;
using CCMS.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace CCMS.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IRepository<Department> _departmentRepository;

        public UserService(
            IRepository<User> userRepository,
            IRepository<Department> departmentRepository,
            IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _departmentRepository = departmentRepository;
            _passwordHasher = passwordHasher;
        }

        public void Register(UserRegisterDTO userDTO)
        {
            User? existingUser = _userRepository.GetAll()
                .FirstOrDefault(u => u.Email == userDTO.Email);

            if (existingUser != null)
                throw new InvalidOperationException("Email already exists.");

            User user = new User
            {
                FullName = userDTO.FullName,
                Email = userDTO.Email,
                Role = "Resident",
                DepartmentId = null
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                userDTO.Password
            );

            _userRepository.Add(user);
            _userRepository.Save();
        }

        public void RegisterStaff(UserRegisterDTO userDTO, int departmentId)
        {
            RegisterDepartmentUser(userDTO, departmentId, "Staff");
        }

        public void RegisterManager(UserRegisterDTO userDTO, int departmentId)
        {
            RegisterDepartmentUser(userDTO, departmentId, "Department Manager");
        }

        private void RegisterDepartmentUser(
            UserRegisterDTO userDTO,
            int departmentId,
            string role)
        {
            User? existingUser = _userRepository.GetAll()
                .FirstOrDefault(u => u.Email == userDTO.Email);

            if (existingUser != null)
                throw new InvalidOperationException("Email already exists.");

            Department? department = _departmentRepository.GetById(departmentId);

            if (department == null)
                throw new InvalidOperationException("Department not found.");

            User user = new User
            {
                FullName = userDTO.FullName,
                Email = userDTO.Email,
                Role = role,
                DepartmentId = departmentId
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                userDTO.Password
            );

            _userRepository.Add(user);
            _userRepository.Save();
        }

        public UserDTO? Login(UserLoginDTO userDTO)
        {
            User? user = _userRepository.GetAll()
                .FirstOrDefault(u => u.Email == userDTO.Email);

            if (user == null)
                return null;

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                userDTO.Password
            );

            if (result == PasswordVerificationResult.Failed)
                return null;

            return new UserDTO
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                DepartmentId = user.DepartmentId
            };
        }
        
        public List<StaffListDTO> GetStaffByDepartment(int departmentId)
        {
            return _userRepository.GetAll()
                .Where(u => u.DepartmentId == departmentId && u.Role == "Staff")
                .Select(u => new StaffListDTO
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email
                })
                .ToList();
        }
    }
}
