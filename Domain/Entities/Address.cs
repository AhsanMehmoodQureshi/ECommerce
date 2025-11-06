using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    using Domain.Enums;
    using System.ComponentModel.DataAnnotations;

    public class Address
    {
        [Key]
        public int AddressId { get; set; }

        public int? UserId { get; set; }

        [MaxLength(250)]
        public string? StreetAddress { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? StateProvince { get; set; }

        [MaxLength(20)]
        public string? PostalCode { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        [MaxLength(50)]
        public AddressType AddressType { get; set; } = AddressType.Shipping; // e.g. shipping, billing, home, work

        // Navigation
        // public User? User { get; set; }
    }

}
