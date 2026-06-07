namespace APBD_1.Models
{
    public class Order
    {
        public int ID { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? FulfilledAt { get; set; }

        //FK
        public int ClientID { get; set; }

        public Client Client { get; set; } = null!;

        //FK
        public int StatusID { get; set; }
        public Status Status { get; set; } = null!;

        public ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();

    }
}
