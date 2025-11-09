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
    public class ItemsGroupsController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public ItemsGroupsController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/ItemsGroups
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemsGroups>>> GetItemsGroup()
        {
            return await _context.ItemsGroup.ToListAsync();
        }

        // GET: api/ItemsGroups/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemsGroups>> GetItemsGroups(int id)
        {
            var itemsGroups = await _context.ItemsGroup.FindAsync(id);

            if (itemsGroups == null)
            {
                return NotFound();
            }

            return itemsGroups;
        }

        // PUT: api/ItemsGroups/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutItemsGroups(int id, ItemsGroups itemsGroups)
        {
            if (id != itemsGroups.Id)
            {
                return BadRequest();
            }

            _context.Entry(itemsGroups).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemsGroupsExists(id))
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

        // POST: api/ItemsGroups
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ItemsGroups>> PostItemsGroups(ItemsGroups itemsGroups)
        {
            _context.ItemsGroup.Add(itemsGroups);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetItemsGroups", new { id = itemsGroups.Id }, itemsGroups);
        }

        // DELETE: api/ItemsGroups/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItemsGroups(int id)
        {
            var itemsGroups = await _context.ItemsGroup.FindAsync(id);
            if (itemsGroups == null)
            {
                return NotFound();
            }

            _context.ItemsGroup.Remove(itemsGroups);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ItemsGroupsExists(int id)
        {
            return _context.ItemsGroup.Any(e => e.Id == id);
        }
    }
}
