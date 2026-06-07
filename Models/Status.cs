using System.ComponentModel.DataAnnotations;

namespace APBD_1.Models
{
    public class Status
    {
        public int ID { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = null!;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
