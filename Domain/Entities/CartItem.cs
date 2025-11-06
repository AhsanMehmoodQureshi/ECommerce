using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class CartItem :BaseModel
    {
        [Key]
        public int CartItemId { get; set; }

        [ForeignKey("ShoppingCart")]
        public int CartId { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        //public ShoppingCart ShoppingCart { get; set; } = null!;
        //public Product Product { get; set; } = null!;
    }

}
