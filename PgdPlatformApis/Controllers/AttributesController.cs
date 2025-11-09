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
    public class AttributesController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public AttributesController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/Attributes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Attributes>>> GetAttribute()
        {
            return await _context.Attribute.ToListAsync();
        }

        // GET: api/Attributes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Attributes>> GetAttributes(int id)
        {
            var attributes = await _context.Attribute.FindAsync(id);

            if (attributes == null)
            {
                return NotFound();
            }

            return attributes;
        }

        // PUT: api/Attributes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAttributes(int id, Attributes attributes)
        {
            if (id != attributes.AttributeID)
            {
                return BadRequest();
            }

            _context.Entry(attributes).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AttributesExists(id))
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

        // POST: api/Attributes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Attributes>> PostAttributes(Attributes attributes)
        {
            _context.Attribute.Add(attributes);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAttributes", new { id = attributes.AttributeID }, attributes);
        }

        // DELETE: api/Attributes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttributes(int id)
        {
            var attributes = await _context.Attribute.FindAsync(id);
            if (attributes == null)
            {
                return NotFound();
            }

            _context.Attribute.Remove(attributes);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AttributesExists(int id)
        {
            return _context.Attribute.Any(e => e.AttributeID == id);
        }
    }
}
