using System.ComponentModel.DataAnnotations;

namespace APBD_1.Models
{
    public class Product
    {
        public int ID { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();
    }
}
