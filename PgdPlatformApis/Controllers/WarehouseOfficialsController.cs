using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;

namespace PgdPlatformApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseOfficialsController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public WarehouseOfficialsController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/WarehouseOfficials
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarehouseOfficials>>> GetWarehouseOfficial()
        {
            return await _context.WarehouseOfficial.ToListAsync();
        }

        // GET: api/WarehouseOfficials/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseOfficials>> GetWarehouseOfficials(long id)
        {
            var warehouseOfficials = await _context.WarehouseOfficial.FindAsync(id);

            if (warehouseOfficials == null)
            {
                return NotFound();
            }

            return warehouseOfficials;
        }

        // PUT: api/WarehouseOfficials/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWarehouseOfficials(long id, WarehouseOfficials warehouseOfficials)
        {
            if (id != warehouseOfficials.WarehouseOfficialID)
            {
                return BadRequest();
            }

            _context.Entry(warehouseOfficials).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WarehouseOfficialsExists(id))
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

        // POST: api/WarehouseOfficials
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WarehouseOfficials>> PostWarehouseOfficials(WarehouseOfficials warehouseOfficials)
        {
            _context.WarehouseOfficial.Add(warehouseOfficials);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWarehouseOfficials", new { id = warehouseOfficials.WarehouseOfficialID }, warehouseOfficials);
        }

        // DELETE: api/WarehouseOfficials/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWarehouseOfficials(long id)
        {
            var warehouseOfficials = await _context.WarehouseOfficial.FindAsync(id);
            if (warehouseOfficials == null)
            {
                return NotFound();
            }

            _context.WarehouseOfficial.Remove(warehouseOfficials);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WarehouseOfficialsExists(long id)
        {
            return _context.WarehouseOfficial.Any(e => e.WarehouseOfficialID == id);
        }
    }
}
