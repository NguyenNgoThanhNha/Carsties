using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AuctionService.Data;
using AuctionService.Entities;

namespace AuctionService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuctionsController : ControllerBase
{
    private readonly AuctionDbContext _context;

    public AuctionsController(AuctionDbContext context)
    {
        _context = context;
    }

    // GET: api/auctions
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Auction>>> GetAll()
    {
        var auctions = await _context.Auctions.Include(x => x.Item).ToListAsync();
        return Ok(auctions);
    }
}