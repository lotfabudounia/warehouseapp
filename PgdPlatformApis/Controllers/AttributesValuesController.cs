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
    public class AttributesValuesController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public AttributesValuesController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/AttributesValues
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttributesValues>>> GetAttributesValue()
        {
            return await _context.AttributesValue.ToListAsync();
        }

        // GET: api/AttributesValues/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AttributesValues>> GetAttributesValues(long id)
        {
            var attributesValues = await _context.AttributesValue.FindAsync(id);

            if (attributesValues == null)
            {
                return NotFound();
            }

            return attributesValues;
        }

        // PUT: api/AttributesValues/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAttributesValues(long id, AttributesValues attributesValues)
        {
            if (id != attributesValues.AttributesValueID)
            {
                return BadRequest();
            }

            _context.Entry(attributesValues).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AttributesValuesExists(id))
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

        // POST: api/AttributesValues
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<AttributesValues>> PostAttributesValues(AttributesValues attributesValues)
        {
            _context.AttributesValue.Add(attributesValues);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAttributesValues", new { id = attributesValues.AttributesValueID }, attributesValues);
        }

        // DELETE: api/AttributesValues/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttributesValues(long id)
        {
            var attributesValues = await _context.AttributesValue.FindAsync(id);
            if (attributesValues == null)
            {
                return NotFound();
            }

            _context.AttributesValue.Remove(attributesValues);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AttributesValuesExists(long id)
        {
            return _context.AttributesValue.Any(e => e.AttributesValueID == id);
        }
    }
}
