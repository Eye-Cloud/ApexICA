using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

[Route("api/[controller]")]
[ApiController]
public class FoodItemsController : ControllerBase
{
    private readonly CateringDbContext _context;
    public FoodItemsController(CateringDbContext context)
    {
        _context = context;
    }

    // GET: api/FoodItems
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FoodItems>>> GetFoodItems()
    {
        return await _context.FoodItems.ToListAsync();
    }

    // GET: api/FoodItems/5
    [HttpGet("{foodid}:int")]
    public async Task<ActionResult<FoodItems>> GetFoodItems(int foodid)
    {
        var fooditems = await _context.FoodItems.FindAsync(foodid);

        if (fooditems == null)
        {
            return NotFound();
        }

        return fooditems;
    }

    // PUT: api/FoodItems/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{foodid}")]
    public async Task<IActionResult> PutFoodItems(int? foodid, FoodItems fooditems)
    {
        if (foodid != fooditems.FoodId)
        {
            return BadRequest();
        }

        _context.Entry(fooditems).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FoodItemsExists(foodid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/FoodItems
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<FoodItems>> PostFoodItems(FoodItems fooditems)
    {
        _context.FoodItems.Add(fooditems);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFoodItems", new { foodid = fooditems.FoodId }, fooditems);
    }

    // DELETE: api/FoodItems/5
    [HttpDelete("{foodid}")]
    public async Task<IActionResult> DeleteFoodItems(int? foodid)
    {
        var fooditems = await _context.FoodItems.FindAsync(foodid);
        if (fooditems == null)
        {
            return NotFound();
        }

        _context.FoodItems.Remove(fooditems);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FoodItemsExists(int? foodid)
    {
        return _context.FoodItems.Any(e => e.FoodId == foodid);
    }
}
