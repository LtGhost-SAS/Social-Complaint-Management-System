using CCMS.BLL.DTOs;
using CCMS.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CCMS.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // GET: api/department
        [Authorize]
        [HttpGet]
        public IActionResult GetAllDepartments()
        {
            var departments = _departmentService.GetAllDepartments();

            return Ok(departments);
        }

        // GET: api/department/1
        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetDepartmentById(int id)
        {
            var department = _departmentService.GetDepartmentById(id);

            if (department == null)
                return NotFound("Department not found.");

            return Ok(department);
        }

        // POST: api/department
       [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddDepartment(DepartmentCreateDTO departmentDTO)
        {
            _departmentService.AddDepartment(departmentDTO);

            return Ok("Department created successfully.");
        }

        // PUT: api/department/1
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateDepartment(
            int id,
            DepartmentUpdateDTO departmentDTO)
        {
            var department = _departmentService.GetDepartmentById(id);

            if (department == null)
                return NotFound("Department not found.");

            _departmentService.UpdateDepartment(id, departmentDTO);

            return Ok("Department updated successfully.");
        }

        // DELETE: api/department/1
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteDepartment(int id)
        {
            try
            {
                _departmentService.DeleteDepartment(id);
                return Ok("Department deleted successfully.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}