using System.ComponentModel.DataAnnotations;

namespace APBD_1.DTOs
{
    public class FulfillOrderDTO
    {
        [Required]
        [MaxLength(50)]
        public string StatusName { get; set; } = null!;
    }
}
