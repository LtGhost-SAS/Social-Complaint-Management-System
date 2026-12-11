using CCMS.BLL.DTOs;

namespace CCMS.BLL.Interfaces
{
    public interface IComplaintService
    {
        List<ComplaintDTO> GetAllComplaints();

        ComplaintDTO GetComplaintById(int id);

        void AddComplaint(ComplaintCreateDTO complaintDTO, int userId);
        void UpdateComplaint(int id, ComplaintUpdateDTO complaintDTO);

        void DeleteComplaint(int id);
        void AssignComplaint(int complaintId, ComplaintAssignDTO assignDTO);
        // void UpdateComplaintStatus(int complaintId, ComplaintStatusDTO statusDTO);
        
        void UpdateComplaintStatus(
            int complaintId,
            ComplaintStatusDTO statusDTO,
            int currentUserId,
            string currentUserRole
        );
        List<ComplaintDTO> GetAssignedComplaints(int staffId);
    }
}