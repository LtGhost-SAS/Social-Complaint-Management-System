using AutoMapper;
using CCMS.BLL.DTOs;
using CCMS.BLL.Interfaces;
using CCMS.DAL.Interfaces;
using CCMS.DAL.Models;

namespace CCMS.BLL.Services
{
    public class ComplaintService : IComplaintService
    {
        private readonly IRepository<Complaint> _complaintRepository;
        private readonly IMapper _mapper;
        private readonly IRepository<User> _userRepository;

        public ComplaintService(
            IRepository<Complaint> complaintRepository,
            IRepository<User> userRepository,
            IMapper mapper)
        {
            _complaintRepository = complaintRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public List<ComplaintDTO> GetAllComplaints()
        {
            List<Complaint> complaints = _complaintRepository.GetAll(
                "User", "Category", "Department", "AssignedStaff");

            return _mapper.Map<List<ComplaintDTO>>(complaints);
        }

        public List<ComplaintDTO> GetAssignedComplaints(int staffId)
        {
            List<Complaint> complaints = _complaintRepository.GetAll(
                "User", "Category", "Department", "AssignedStaff");

            var assignedComplaints = complaints
                .Where(c => c.AssignedStaffId == staffId)
                .ToList();

            return _mapper.Map<List<ComplaintDTO>>(assignedComplaints);
        }

        public ComplaintDTO GetComplaintById(int id)
        {
            Complaint complaint = _complaintRepository.GetById(
                id, "User", "Category", "Department", "AssignedStaff");

            return _mapper.Map<ComplaintDTO>(complaint);
        }

        public void AddComplaint(ComplaintCreateDTO complaintDTO, int userId)
        {
            Complaint complaint = _mapper.Map<Complaint>(complaintDTO);

            complaint.UserId = userId;
            complaint.Status = "Pending";

            _complaintRepository.Add(complaint);
            _complaintRepository.Save();
        }

        public void UpdateComplaint(int id, ComplaintUpdateDTO complaintDTO)
        {
            Complaint complaint = _complaintRepository.GetById(id);

            if (complaint != null)
            {
                _mapper.Map(complaintDTO, complaint);

                _complaintRepository.Update(complaint);
                _complaintRepository.Save();
            }
        }

        // Resident can update only their own Pending complaint
        public void UpdateResidentComplaint(
            int id,
            ComplaintUpdateDTO complaintDTO,
            int userId)
        {
            Complaint complaint = _complaintRepository.GetById(id);

            if (complaint == null)
                throw new InvalidOperationException("Complaint not found.");

            if (complaint.UserId != userId)
                throw new UnauthorizedAccessException(
                    "You can only update your own complaints.");

            if (complaint.Status != "Pending")
                throw new InvalidOperationException(
                    "You can only update Pending complaints.");

            _mapper.Map(complaintDTO, complaint);

            _complaintRepository.Update(complaint);
            _complaintRepository.Save();
        }

        // Resident can delete only their own Pending complaint
        public void DeleteResidentComplaint(int id, int userId)
        {
            Complaint complaint = _complaintRepository.GetById(id);

            if (complaint == null)
                throw new InvalidOperationException("Complaint not found.");

            if (complaint.UserId != userId)
                throw new UnauthorizedAccessException(
                    "You can only delete your own complaints.");

            if (complaint.Status != "Pending")
                throw new InvalidOperationException(
                    "You can only delete Pending complaints.");

            _complaintRepository.Delete(complaint);
            _complaintRepository.Save();
        }

        // Existing Admin delete
        public void DeleteComplaint(int id)
        {
            Complaint complaint = _complaintRepository.GetById(id);

            if (complaint != null)
            {
                _complaintRepository.Delete(complaint);
                _complaintRepository.Save();
            }
        }

        public void AssignComplaint(int complaintId, ComplaintAssignDTO assignDTO)
        {
            var complaint = _complaintRepository.GetById(complaintId);

            if (complaint == null)
                throw new Exception("Complaint not found.");

            var staff = _userRepository.GetById(assignDTO.AssignedStaffId);

            if (staff == null)
                throw new InvalidOperationException("User not found.");

            if (staff.Role != "Staff")
                throw new InvalidOperationException(
                    "Only Staff users can be assigned to complaints.");

            if (staff.DepartmentId != complaint.DepartmentId)
                throw new InvalidOperationException(
                    "Staff must belong to the same department as the complaint.");

            complaint.AssignedStaffId = assignDTO.AssignedStaffId;
            complaint.Deadline = assignDTO.Deadline;
            complaint.Status = "Assigned";

            _complaintRepository.Update(complaint);
            _complaintRepository.Save();
        }

        public void UpdateComplaintStatus(
            int complaintId,
            ComplaintStatusDTO statusDTO,
            int currentUserId,
            string currentUserRole)
        {
            var complaint = _complaintRepository.GetById(complaintId);

            if (complaint == null)
                throw new Exception("Complaint not found.");

            if (currentUserRole == "Staff" &&
                complaint.AssignedStaffId != currentUserId)
            {
                throw new InvalidOperationException(
                    "You can only update complaints assigned to you.");
            }

            if (complaint.Status == "Assigned" &&
                statusDTO.Status == "In Progress")
            {
                complaint.Status = "In Progress";
            }
            else if (complaint.Status == "In Progress" &&
                     statusDTO.Status == "Resolved")
            {
                complaint.Status = "Resolved";
            }
            else
            {
                throw new InvalidOperationException(
                    $"Cannot change status from {complaint.Status} to {statusDTO.Status}.");
            }

            _complaintRepository.Update(complaint);
            _complaintRepository.Save();
        }

        // Staff Work Update
        public void UpdateComplaintWork(
            int complaintId,
            ComplaintWorkUpdateDTO workUpdateDTO,
            int staffId)
        {
            var complaint = _complaintRepository.GetById(complaintId);

            if (complaint == null)
                throw new Exception("Complaint not found.");

            if (complaint.AssignedStaffId != staffId)
            {
                throw new InvalidOperationException(
                    "You can only update complaints assigned to you.");
            }

            if (complaint.Status == "Assigned")
            {
                if (workUpdateDTO.Status != "In Progress")
                {
                    throw new InvalidOperationException(
                        "An assigned complaint must first be moved to In Progress.");
                }
            }
            else if (complaint.Status == "In Progress")
            {
                if (workUpdateDTO.Status != "In Progress" &&
                    workUpdateDTO.Status != "Resolved")
                {
                    throw new InvalidOperationException("Invalid work status.");
                }
            }
            else
            {
                throw new InvalidOperationException(
                    "This complaint cannot receive further work updates.");
            }

            if (string.IsNullOrWhiteSpace(workUpdateDTO.ProgressDescription))
            {
                throw new InvalidOperationException(
                    "Progress description is required.");
            }

            string originalDescription = complaint.Description ?? "";

            string workUpdate =
                "\n\n--- Staff Work Update ---\n" +
                "Status: " + workUpdateDTO.Status + "\n" +
                "Progress: " + workUpdateDTO.ProgressDescription.Trim();

            if (!string.IsNullOrWhiteSpace(workUpdateDTO.Remarks))
            {
                workUpdate += "\nRemarks: " +
                              workUpdateDTO.Remarks.Trim();
            }

            complaint.Description = originalDescription + workUpdate;
            complaint.Status = workUpdateDTO.Status;

            _complaintRepository.Update(complaint);
            _complaintRepository.Save();
        }
    }
}