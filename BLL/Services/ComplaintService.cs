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

        // public List<ComplaintDTO> GetAllComplaints()
        // {
        //     List<Complaint> complaints = _complaintRepository.GetAll();
        //
        //     return _mapper.Map<List<ComplaintDTO>>(complaints);
        // }
        public List<ComplaintDTO> GetAllComplaints()
        {
            List<Complaint> complaints = _complaintRepository.GetAll(
                "User",
                "Category",
                "Department",
                "AssignedStaff"
            );

            return _mapper.Map<List<ComplaintDTO>>(complaints);
        }
        
        public List<ComplaintDTO> GetAssignedComplaints(int staffId)
        {
            List<Complaint> complaints = _complaintRepository.GetAll(
                "User",
                "Category",
                "Department",
                "AssignedStaff"
            );

            var assignedComplaints = complaints
                .Where(c => c.AssignedStaffId == staffId)
                .ToList();

            return _mapper.Map<List<ComplaintDTO>>(assignedComplaints);
        }

        public ComplaintDTO GetComplaintById(int id)
        {
            Complaint complaint = _complaintRepository.GetById(
                id,
                "User",
                "Category",
                "Department",
                "AssignedStaff"
            );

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

            // Check whether the assigned user exists
            var staff = _userRepository.GetById(assignDTO.AssignedStaffId);

            if (staff == null)
                throw new InvalidOperationException("User not found.");

            // Only Staff can be assigned
            if (staff.Role != "Staff")
                throw new InvalidOperationException(
                    "Only Staff users can be assigned to complaints."
                );
            
            // Check whether Staff belongs to the same department
            if (staff.DepartmentId != complaint.DepartmentId)
            {
                throw new InvalidOperationException(
                    "Staff must belong to the same department as the complaint."
                );
            }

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

            // Staff can update only their assigned complaints
            if (currentUserRole == "Staff" &&
                complaint.AssignedStaffId != currentUserId)
            {
                throw new InvalidOperationException(
                    "You can only update complaints assigned to you."
                );
            }

            // Validate status transition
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
                    $"Cannot change status from {complaint.Status} to {statusDTO.Status}."
                );
            }

            _complaintRepository.Update(complaint);
            _complaintRepository.Save();
        }


    }
}