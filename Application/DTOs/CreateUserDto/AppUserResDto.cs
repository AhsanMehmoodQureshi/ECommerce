
using Domain.Enums;

namespace Application.DTOs.CreateUserDto
{
   public class AppUserResDto
    {
        public Guid UserID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public AppUserRole? Role { get; set; }
        public UserStatusEnum Status { get; set; } 
    }
}
