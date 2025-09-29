using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EshopApi.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EshopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesPersonController : ControllerBase
    {
        private readonly MyDbContext _context;

        public SalesPersonController(MyDbContext context)
        {
            _context = context;
        }

        // GET: api/SalesPerson
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalesPerson>>> GetSalesPersons()
        {
            return await _context.SalesPersons
                .Include(s => s.Orders) // بارگذاری سفارش‌های مرتبط
                .AsNoTracking()
                .ToListAsync();
        }

        // GET: api/SalesPerson/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SalesPerson>> GetSalesPerson(int id)
        {
            var salesPerson = await _context.SalesPersons
                .Include(s => s.Orders)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SalesPersonId == id);

            if (salesPerson == null)
            {
                return NotFound("SalesPerson not found.");
            }

            return salesPerson;
        }

        // POST: api/SalesPerson
        [HttpPost]
        public async Task<ActionResult<SalesPerson>> CreateSalesPerson(SalesPerson salesPerson)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _context.SalesPersons.Add(salesPerson);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetSalesPerson), new { id = salesPerson.SalesPersonId }, salesPerson);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/SalesPerson/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSalesPerson(int id, SalesPerson salesPerson)
        {
            if (id != salesPerson.SalesPersonId)
            {
                return BadRequest("SalesPerson ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _context.Entry(salesPerson).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalesPersonExists(id))
                {
                    return NotFound("SalesPerson not found.");
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

            return NoContent();
        }

        // DELETE: api/SalesPerson/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSalesPerson(int id)
        {
            var salesPerson = await _context.SalesPersons.FindAsync(id);
            if (salesPerson == null)
            {
                return NotFound("SalesPerson not found.");
            }

            try
            {
                _context.SalesPersons.Remove(salesPerson);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        private bool SalesPersonExists(int id)
        {
            return _context.SalesPersons.Any(e => e.SalesPersonId == id);
        }
    }
}







































































































































