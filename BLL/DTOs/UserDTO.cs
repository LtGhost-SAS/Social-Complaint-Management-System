namespace CCMS.BLL.DTOs
{
    public class UserDTO
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public int? DepartmentId { get; set; }
    }
}