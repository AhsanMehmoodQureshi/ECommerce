using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Application.DTOs.LoginDto
{
    public class LoginResDto
    {
        public string? Email { get; set; }
        public Guid? UserID { get; set; }
        public bool? Password { get; set; }
        public UserStatusEnum? status { get; set; }
        public AppUserRole? role { get; set; }
    }
}
