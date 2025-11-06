using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal UnitPrice { get; set; } // Snapshot of product price at time of order

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Subtotal { get; set; } // Calculated = Quantity * UnitPrice

        // Navigation Properties
        //public Order Order { get; set; } = null!;
        //public Product Product { get; set; } = null!;
    }
}
