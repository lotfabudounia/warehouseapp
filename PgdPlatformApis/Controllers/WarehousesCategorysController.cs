using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeInfo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PgdPlatformApis.Models;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;

namespace PgdPlatformApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehousesCategorysController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public WarehousesCategorysController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/WarehousesCategorys
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarehousesCategorys>>> GetWarehousesCategory()
        {
            return await _context.WarehousesCategory.ToListAsync();
        }

        // GET: api/WarehousesCategorys/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WarehousesCategorys>> GetWarehousesCategorys(long id)
        {
            var warehousesCategorys = await _context.WarehousesCategory.FindAsync(id);

            if (warehousesCategorys == null)
            {
                return NotFound();
            }

            return warehousesCategorys;
        }

        // PUT: api/WarehousesCategorys/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWarehousesCategorys(long id, WarehousesCategorys warehousesCategorys)
        {
            if (id != warehousesCategorys.WarehousesCategoryID)
            {
                return BadRequest();
            }

            _context.Entry(warehousesCategorys).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WarehousesCategorysExists(id))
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

        // POST: api/WarehousesCategorys
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WarehousesCategorys>> PostWarehousesCategorys(WarehousesCategorys warehousesCategorys)
        {
            _context.WarehousesCategory.Add(warehousesCategorys);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWarehousesCategorys", new { id = warehousesCategorys.WarehousesCategoryID }, warehousesCategorys);
        }

        // DELETE: api/WarehousesCategorys/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWarehousesCategorys(long id)
        {
            var warehousesCategorys = await _context.WarehousesCategory.FindAsync(id);
            if (warehousesCategorys == null)
            {
                return NotFound();
            }

            _context.WarehousesCategory.Remove(warehousesCategorys);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WarehousesCategorysExists(long id)
        {
            return _context.WarehousesCategory.Any(e => e.WarehousesCategoryID == id);
        }
    }
}
