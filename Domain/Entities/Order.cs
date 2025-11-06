using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Order :BaseModel
    {
        [Key]
        public int OrderId { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalAmount { get; set; }

        public OrderStatus OrderStatus { get; set; }

        [ForeignKey("ShippingAddress")]
        public int ShippingAddressId { get; set; }

        [ForeignKey("BillingAddress")]
        public int BillingAddressId { get; set; }

        [ForeignKey("Payment")]
        public int? PaymentId { get; set; }

        public string? ShippingMethod { get; set; }         // nullable
        public string? TrackingNumber { get; set; }         // nullable

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? DiscountAmount { get; set; }

        //// Navigation Properties
        //public User User { get; set; }
        //public Address ShippingAddress { get; set; }
        //public Address BillingAddress { get; set; }
        //public Payment? Payment { get; set; }
    }

}
