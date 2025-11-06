using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Entities
{
    public class AppUser : BaseModel
    {
        [Key]
        public Guid UserID { get; set; } = Guid.NewGuid();
        [MaxLength(30)]
        public string? FirstName { get; set; }
        [MaxLength(30)]
        public string? LastName { get; set; }
        [MaxLength(50)]
        public string? Email { get; set; }
        [MaxLength(10)]
        public string? Gender { get; set; }
        [MaxLength(15)]
        public string? PhoneNumber { get; set; }
        [MaxLength(250)]
        public string? Password { get; set; }
        [MaxLength(15)]
        public AppUserRole? Role { get; set; }
        [MaxLength(10)]
        public UserStatusEnum Status { get; set; } = UserStatusEnum.Active;

    }
}
