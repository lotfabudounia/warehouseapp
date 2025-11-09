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
    public class GroupCategorysController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public GroupCategorysController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: api/GroupCategorys
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GroupCategorys>>> GetGroupCategory()
        {
            return await _context.GroupCategory.ToListAsync();
        }

        // GET: api/GroupCategorys/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GroupCategorys>> GetGroupCategorys(int id)
        {
            var groupCategorys = await _context.GroupCategory.FindAsync(id);

            if (groupCategorys == null)
            {
                return NotFound();
            }

            return groupCategorys;
        }

        // PUT: api/GroupCategorys/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGroupCategorys(int id, GroupCategorys groupCategorys)
        {
            if (id != groupCategorys.GroupCategoryId)
            {
                return BadRequest();
            }

            _context.Entry(groupCategorys).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GroupCategorysExists(id))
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

        // POST: api/GroupCategorys
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<GroupCategorys>> PostGroupCategorys(GroupCategorys groupCategorys)
        {
            _context.GroupCategory.Add(groupCategorys);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetGroupCategorys", new { id = groupCategorys.GroupCategoryId }, groupCategorys);
        }

        // DELETE: api/GroupCategorys/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGroupCategorys(int id)
        {
            var groupCategorys = await _context.GroupCategory.FindAsync(id);
            if (groupCategorys == null)
            {
                return NotFound();
            }

            _context.GroupCategory.Remove(groupCategorys);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GroupCategorysExists(int id)
        {
            return _context.GroupCategory.Any(e => e.GroupCategoryId == id);
        }
    }
}
