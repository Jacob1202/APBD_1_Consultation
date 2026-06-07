using APBD_1.Data;
using APBD_1.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APBD_1.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {

            var order = await _context.Orders
                .Where(x => x.ID == id)
                .Select(s => new OrderDTO
                {
                    Id = s.ID,
                    CreatedAt = s.CreatedAt,
                    FulfilledAt = s.FulfilledAt,
                    Status = s.Status.Name,
                    Client = new ClientDTO
                    {
                        FirstName = s.Client.FirstName,
                        LastName = s.Client.LastName
                    },
                    Products = s.ProductOrders.Select(po => new ProductDTO
                    {
                        Name = po.Product.Name,
                        Price = po.Product.Price,
                        Amount = po.Amount
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if(order is null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        [HttpPut("{id}/fulfill")]
        public async Task<IActionResult> FulfillOrder(int id, [FromBody] FulfillOrderDTO dto)
        {
            // fetching the order + its related data productOrders and Status 
            var order = await _context.Orders
                .Include(o => o.ProductOrders)
                .Include(s => s.Status)
                .FirstOrDefaultAsync(o => o.ID == id);

            if(order is null)
            {
                return NotFound();
            }

            if(order.Status.Name == "Completed")
            {
                return Conflict("Order already completed");
            }    

            var status = await _context.Statuses    //StatusName = "abdasehaskjrfbasr" -> null | StatusName = "Completed" -> Status object
                .FirstOrDefaultAsync(s => s.Name == dto.StatusName);

            if (status is null)
            {
                return NotFound();
            }

            order.StatusID = status.ID;
            order.FulfilledAt = DateTime.Now;
            order.ProductOrders.Clear();

            await _context.SaveChangesAsync();

            return NoContent(); 
        }
    }
}
