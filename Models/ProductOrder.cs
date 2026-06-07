namespace APBD_1.Models
{
    public class ProductOrder
    {
        public int ProductID { get; set; }
        public Product Product { get; set; } = null!;

        public int OrderID { get; set; }
        public Order Order { get; set; } = null!;

        public int Amount { get; set; }
    }
}
