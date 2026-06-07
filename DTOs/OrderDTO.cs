namespace APBD_1.DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? FulfilledAt { get; set; }

        public string Status { get; set; } = null!;

        public ClientDTO Client { get; set; } = null!;

        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();
    }

    public class ClientDTO
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
    }

    public class ProductDTO
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int Amount { get; set; }
    }

}
