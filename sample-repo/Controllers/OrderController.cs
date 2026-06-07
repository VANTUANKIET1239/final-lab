using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SampleRepo.Models;

namespace SampleRepo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _db;
    public OrderController(AppDbContext db) => _db = db;

    // Loop fetch Customer cho mỗi order → 1 query gốc + N query con.
    // Với 100 orders = 101 round-trips DB.
    [HttpGet("with-customer")]
    public async Task<IActionResult> GetOrdersWithCustomers(CancellationToken ct)
    {
        var orders = await _db.Orders.ToListAsync(ct);
        foreach (var o in orders)
        {
            o.Customer = await _db.Users.FindAsync(new object[] { o.CustomerId }, ct);
        }
        return Ok(orders);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        return Ok(await _db.Orders.AsNoTracking().ToListAsync(ct));
    }
}
