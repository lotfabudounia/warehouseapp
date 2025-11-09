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
    public class WarehouseNaturesController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public WarehouseNaturesController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/WarehouseNatures
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarehouseNatures>>> GetWarehouseNature()
        {
            return await _context.WarehouseNature.ToListAsync();
        }

        // GET: api/WarehouseNatures/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseNatures>> GetWarehouseNatures(long id)
        {
            var warehouseNatures = await _context.WarehouseNature.FindAsync(id);

            if (warehouseNatures == null)
            {
                return NotFound();
            }

            return warehouseNatures;
        }

        // PUT: api/WarehouseNatures/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWarehouseNatures(long id, WarehouseNatures warehouseNatures)
        {
            if (id != warehouseNatures.WarehouseNatureID)
            {
                return BadRequest();
            }

            _context.Entry(warehouseNatures).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WarehouseNaturesExists(id))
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

        // POST: api/WarehouseNatures
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WarehouseNatures>> PostWarehouseNatures(WarehouseNatures warehouseNatures)
        {
            _context.WarehouseNature.Add(warehouseNatures);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWarehouseNatures", new { id = warehouseNatures.WarehouseNatureID }, warehouseNatures);
        }

        // DELETE: api/WarehouseNatures/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWarehouseNatures(long id)
        {
            var warehouseNatures = await _context.WarehouseNature.FindAsync(id);
            if (warehouseNatures == null)
            {
                return NotFound();
            }

            _context.WarehouseNature.Remove(warehouseNatures);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WarehouseNaturesExists(long id)
        {
            return _context.WarehouseNature.Any(e => e.WarehouseNatureID == id);
        }
    }
}
