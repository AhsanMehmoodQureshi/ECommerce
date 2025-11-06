using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Application.DTOs.AppUserDto
{
    public class CreateUserReqDto
    {
        [Required(ErrorMessage = "First name is required")]
        [MinLength(3, ErrorMessage = "First name must be at least 3 characters")]
        [MaxLength(30, ErrorMessage = "First name cannot exceed 30 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First name can contain only letters and spaces")]
        public string? FirstName { get; set; }
        [Required(ErrorMessage = "Last name is required")]
        [MinLength(3, ErrorMessage = "Last name must be at least 3 characters")]
        [MaxLength(30, ErrorMessage = "Last name cannot exceed 30 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "last name can contain only letters and spaces")]
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Password { get; set; }
        public AppUserRole? Role { get; set; }

    }
}
