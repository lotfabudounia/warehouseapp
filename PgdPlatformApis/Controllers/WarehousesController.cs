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
    public class WarehousesController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public WarehousesController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/Warehouses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Warehouses>>> GetWarehouse()
        {
            return await _context.Warehouse.ToListAsync();
        }

        // GET: api/Warehouses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Warehouses>> GetWarehouses(long id)
        {
            var warehouses = await _context.Warehouse.FindAsync(id);

            if (warehouses == null)
            {
                return NotFound();
            }

            return warehouses;
        }

        // PUT: api/Warehouses/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWarehouses(long id, Warehouses warehouses)
        {
            if (id != warehouses.WarehouseID)
            {
                return BadRequest();
            }

            _context.Entry(warehouses).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WarehousesExists(id))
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

        // POST: api/Warehouses
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Warehouses>> PostWarehouses(Warehouses warehouses)
        {
            _context.Warehouse.Add(warehouses);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWarehouses", new { id = warehouses.WarehouseID }, warehouses);
        }

        // DELETE: api/Warehouses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWarehouses(long id)
        {
            var warehouses = await _context.Warehouse.FindAsync(id);
            if (warehouses == null)
            {
                return NotFound();
            }

            _context.Warehouse.Remove(warehouses);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WarehousesExists(long id)
        {
            return _context.Warehouse.Any(e => e.WarehouseID == id);
        }
    }
}
