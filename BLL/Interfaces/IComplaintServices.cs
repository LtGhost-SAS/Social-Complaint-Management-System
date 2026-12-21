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

        void UpdateResidentComplaint(
            int id,
            ComplaintUpdateDTO complaintDTO,
            int userId);

        void DeleteResidentComplaint(int id, int userId);

        void AssignComplaint(int complaintId, ComplaintAssignDTO assignDTO);

        void UpdateComplaintStatus(
            int complaintId,
            ComplaintStatusDTO statusDTO,
            int currentUserId,
            string currentUserRole);

        List<ComplaintDTO> GetAssignedComplaints(int staffId);

        void UpdateComplaintWork(
            int complaintId,
            ComplaintWorkUpdateDTO workUpdateDTO,
            int staffId);
    }
}