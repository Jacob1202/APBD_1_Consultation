using System.ComponentModel.DataAnnotations;

namespace APBD_1.Models
{
    public class Client
    {
        public int ID { get; set; }

        [MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [MaxLength(100)]
        public string LastName { get; set; } = null!;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
