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
    public class ItemsTypesController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public ItemsTypesController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/ItemsTypes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemsTypes>>> GetItemsType()
        {
            return await _context.ItemsType.ToListAsync();
        }

        // GET: api/ItemsTypes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemsTypes>> GetItemsTypes(int id)
        {
            var itemsTypes = await _context.ItemsType.FindAsync(id);

            if (itemsTypes == null)
            {
                return NotFound();
            }

            return itemsTypes;
        }

        // PUT: api/ItemsTypes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutItemsTypes(int id, ItemsTypes itemsTypes)
        {
            if (id != itemsTypes.Id)
            {
                return BadRequest();
            }

            _context.Entry(itemsTypes).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemsTypesExists(id))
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

        // POST: api/ItemsTypes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ItemsTypes>> PostItemsTypes(ItemsTypes itemsTypes)
        {
            _context.ItemsType.Add(itemsTypes);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetItemsTypes", new { id = itemsTypes.Id }, itemsTypes);
        }

        // DELETE: api/ItemsTypes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItemsTypes(int id)
        {
            var itemsTypes = await _context.ItemsType.FindAsync(id);
            if (itemsTypes == null)
            {
                return NotFound();
            }

            _context.ItemsType.Remove(itemsTypes);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ItemsTypesExists(int id)
        {
            return _context.ItemsType.Any(e => e.Id == id);
        }
    }
}
