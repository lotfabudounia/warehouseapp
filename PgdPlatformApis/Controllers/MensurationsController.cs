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
    public class MensurationsController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public MensurationsController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/Mensurations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Mensurations>>> GetMensuration()
        {
            return await _context.Mensuration.ToListAsync();
        }

        // GET: api/Mensurations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Mensurations>> GetMensurations(int id)
        {
            var mensurations = await _context.Mensuration.FindAsync(id);

            if (mensurations == null)
            {
                return NotFound();
            }

            return mensurations;
        }

        // PUT: api/Mensurations/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMensurations(int id, Mensurations mensurations)
        {
            if (id != mensurations.MensurationID)
            {
                return BadRequest();
            }

            _context.Entry(mensurations).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MensurationsExists(id))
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

        // POST: api/Mensurations
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Mensurations>> PostMensurations(Mensurations mensurations)
        {
            _context.Mensuration.Add(mensurations);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMensurations", new { id = mensurations.MensurationID }, mensurations);
        }

        // DELETE: api/Mensurations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMensurations(int id)
        {
            var mensurations = await _context.Mensuration.FindAsync(id);
            if (mensurations == null)
            {
                return NotFound();
            }

            _context.Mensuration.Remove(mensurations);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MensurationsExists(int id)
        {
            return _context.Mensuration.Any(e => e.MensurationID == id);
        }
    }
}
