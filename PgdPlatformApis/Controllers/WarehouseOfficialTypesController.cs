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
    public class WarehouseOfficialTypesController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public WarehouseOfficialTypesController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/WarehouseOfficialTypes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarehouseOfficialTypes>>> GetWarehouseOfficialType()
        {
            return await _context.WarehouseOfficialType.ToListAsync();
        }

        // GET: api/WarehouseOfficialTypes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseOfficialTypes>> GetWarehouseOfficialTypes(long id)
        {
            var warehouseOfficialTypes = await _context.WarehouseOfficialType.FindAsync(id);

            if (warehouseOfficialTypes == null)
            {
                return NotFound();
            }

            return warehouseOfficialTypes;
        }

        // PUT: api/WarehouseOfficialTypes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWarehouseOfficialTypes(long id, WarehouseOfficialTypes warehouseOfficialTypes)
        {
            if (id != warehouseOfficialTypes.WarehouseOfficialTypeID)
            {
                return BadRequest();
            }

            _context.Entry(warehouseOfficialTypes).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WarehouseOfficialTypesExists(id))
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

        // POST: api/WarehouseOfficialTypes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WarehouseOfficialTypes>> PostWarehouseOfficialTypes(WarehouseOfficialTypes warehouseOfficialTypes)
        {
            _context.WarehouseOfficialType.Add(warehouseOfficialTypes);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWarehouseOfficialTypes", new { id = warehouseOfficialTypes.WarehouseOfficialTypeID }, warehouseOfficialTypes);
        }

        // DELETE: api/WarehouseOfficialTypes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWarehouseOfficialTypes(long id)
        {
            var warehouseOfficialTypes = await _context.WarehouseOfficialType.FindAsync(id);
            if (warehouseOfficialTypes == null)
            {
                return NotFound();
            }

            _context.WarehouseOfficialType.Remove(warehouseOfficialTypes);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WarehouseOfficialTypesExists(long id)
        {
            return _context.WarehouseOfficialType.Any(e => e.WarehouseOfficialTypeID == id);
        }
    }
}
