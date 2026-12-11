
using System.Security.Claims;
using CCMS.BLL.DTOs;
using CCMS.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace CCMS.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComplaintController : ControllerBase
    {
        private readonly IComplaintService _complaintService;

        public ComplaintController(IComplaintService complaintService)
        {
            _complaintService = complaintService;
        }

        // GET: api/complaint
        [Authorize(Roles = "Resident,Staff,Department Manager,Admin")]
        [HttpGet]
        public IActionResult GetAllComplaints()
        {
            string? userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
                return Unauthorized("Please login first.");

            var complaints = _complaintService.GetAllComplaints();

            if (User.IsInRole("Resident"))
            {
                complaints = complaints
                    .Where(c => c.UserId == userId)
                    .ToList();
            }
            else if (User.IsInRole("Staff"))
            {
                complaints = _complaintService.GetAssignedComplaints(userId);
            }
            else if (User.IsInRole("Department Manager"))
            {
                string? departmentIdValue = User.FindFirst("DepartmentId")?.Value;

                if (!int.TryParse(departmentIdValue, out int departmentId))
                    return Forbid();

                complaints = complaints
                    .Where(c => c.DepartmentId == departmentId)
                    .ToList();
            }

            return Ok(complaints);
        }
        
        // GET: api/complaint/my-assigned
        [Authorize(Roles = "Staff")]
        [HttpGet("my-assigned")]
        public IActionResult GetMyAssignedComplaints()
        {
            string? userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int staffId))
                return Unauthorized("Please login first.");

            var complaints = _complaintService.GetAssignedComplaints(staffId);

            return Ok(complaints);
        }

        // GET: api/complaint/5
        [Authorize(Roles = "Resident,Staff,Department Manager,Admin")]
        [HttpGet("{id}")]
        public IActionResult GetComplaintById(int id)
        {
            var complaint = _complaintService.GetComplaintById(id);

            if (complaint == null)
            {
                return NotFound("Complaint not found.");
            }

            if (User.IsInRole("Resident"))
            {
                string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!int.TryParse(userIdValue, out int userId))
                    return Unauthorized("Please login first.");

                if (complaint.UserId != userId)
                    return Forbid();
            }
            else if (User.IsInRole("Staff"))
            {
                string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!int.TryParse(userIdValue, out int userId))
                    return Unauthorized("Please login first.");

                if (complaint.AssignedStaffId != userId)
                    return Forbid();
            }
            else if (User.IsInRole("Department Manager"))
            {
                string? departmentIdValue = User.FindFirst("DepartmentId")?.Value;

                if (!int.TryParse(departmentIdValue, out int departmentId))
                    return Forbid();

                if (complaint.DepartmentId != departmentId)
                    return Forbid();
            }

            return Ok(complaint);
        }

        // POST: api/complaint
        [Authorize(Roles = "Resident")]
        [HttpPost]
        public IActionResult AddComplaint(ComplaintCreateDTO complaintDTO)
        {
            // UserId will come from the logged-in user's identity.
            string? userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Unauthorized("Please login first.");
            }

            _complaintService.AddComplaint(complaintDTO, userId);

            return Ok("Complaint created successfully.");
        }

        // PUT: api/complaint/5
        [Authorize(Roles = "Staff,Department Manager,Admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateComplaint(int id, ComplaintUpdateDTO complaintDTO)
        {
            var existingComplaint = _complaintService.GetComplaintById(id);

            if (existingComplaint == null)
                return NotFound("Complaint not found.");

            if (User.IsInRole("Staff"))
            {
                string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!int.TryParse(userIdValue, out int userId))
                    return Unauthorized("Please login first.");

                if (existingComplaint.AssignedStaffId != userId)
                    return Forbid();
            }
            else if (User.IsInRole("Department Manager"))
            {
                string? departmentIdValue = User.FindFirst("DepartmentId")?.Value;

                if (!int.TryParse(departmentIdValue, out int departmentId))
                    return Forbid();

                if (existingComplaint.DepartmentId != departmentId)
                    return Forbid();

                if (complaintDTO.DepartmentId != departmentId)
                    return Forbid();
            }

            _complaintService.UpdateComplaint(id, complaintDTO);

            return Ok("Complaint updated successfully.");
        }

        // DELETE: api/complaint/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteComplaint(int id)
        {
            var existingComplaint = _complaintService.GetComplaintById(id);

            if (existingComplaint == null)
                return NotFound("Complaint not found.");

            _complaintService.DeleteComplaint(id);

            return Ok("Complaint deleted successfully.");
        }
        
        
        [HttpPut("{id}/assign")]
        [Authorize(Roles = "Admin,Department Manager")]
        public IActionResult AssignComplaint(
            int id,
            ComplaintAssignDTO assignDTO)
        {
            try
            {
                _complaintService.AssignComplaint(id, assignDTO);

                return Ok("Complaint assigned successfully.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                if (ex.Message == "Complaint not found.")
                    return NotFound(ex.Message);

                throw;
            }
        }

        [Authorize(Roles = "Staff,Department Manager,Admin")]
        [HttpPut("{id}/status")]
        public IActionResult UpdateComplaintStatus(
            int id,
            ComplaintStatusDTO statusDTO)
        {
            try
            {
                string? userIdValue = User.FindFirstValue(
                    ClaimTypes.NameIdentifier
                );

                if (!int.TryParse(userIdValue, out int currentUserId))
                    return Unauthorized("Please login first.");

                string? currentUserRole = User.FindFirstValue(
                    ClaimTypes.Role
                );

                _complaintService.UpdateComplaintStatus(
                    id,
                    statusDTO,
                    currentUserId,
                    currentUserRole ?? ""
                );

                return Ok("Complaint status updated successfully.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                if (ex.Message == "Complaint not found.")
                    return NotFound(ex.Message);

                throw;
            }
        }
    }
}
