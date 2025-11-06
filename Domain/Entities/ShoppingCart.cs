using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ShoppingCart : BaseModel
    {
        [Key]
        public int CartId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        // One cart per user — unique constraint can be added in DbContext Fluent API

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        //public User User { get; set; } = null!;
    }
}
