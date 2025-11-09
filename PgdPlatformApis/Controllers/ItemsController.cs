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
    public class ItemsController : ControllerBase
    {
        private readonly StocksDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ItemsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: api/Items
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Items>>> GetItem()
        {
            return await _context.Item.Include(a => a.ItemsGroup).Include(a => a.ItemsType).ToListAsync();
        }

        // GET: api/Items/5
        [HttpGet("{pageNo}/{pageSize}/{searchText}/{searchval}")]
        public async Task<ActionResult<ListResponse<Items>>> GetItems(int pageNo, string pageSize, int searchText, string searchval)
        {
            ListResponse<Items> response = new ListResponse<Items>();
            try
            {
                int index;
                int count = int.Parse(pageSize);

                if (pageNo == 1)
                    index = 0;
                else
                    index = ((pageNo - 1) * count);
                if (count < 1) { count = 10; }
                switch (searchText)
                {
                    case 1:
                        response.recordsTotal = _context.Item?.Where(x => (x.Code.ToString()).Contains(searchval)).Count();
                        response.recordsFiltered = response.recordsTotal;
                        response.data = await _context.Item?.Include(x => x.ItemsType).Include(x => x.ItemsGroup).
                                        Skip(index).Take(count).Where(x => (x.Code.ToString()).Contains(searchval)).ToListAsync();
                        response.draw = pageNo;
                        response.Code = "0";
                        response.Message = "No Error";
                        return response;
                    case 2:
                        response.recordsTotal = _context.Item?.Where(x => (x.Name.ToString()).Contains(searchval)).Count();
                        response.recordsFiltered = response.recordsTotal;
                        response.data = await _context.Item?.Include(x => x.ItemsType).Include(x => x.ItemsGroup).
                                        Skip(index).Take(count).Where(x => (x.Name.ToString()).Contains(searchval)).ToListAsync();
                        response.draw = pageNo;
                        response.Code = "0";
                        response.Message = "No Error";
                        return response;
                    case 3:
                        response.recordsTotal = _context.Item?.Where(x => (x.ItemsGroup.ItemsGroupName.ToString()).Contains(searchval)).Count();
                        response.recordsFiltered = response.recordsTotal;
                        response.data = await _context.Item?.Include(x => x.ItemsType).Include(x => x.ItemsGroup).
                                        Skip(index).Take(count).Where(x => (x.ItemsGroup.ItemsGroupName.ToString()).Contains(searchval)).ToListAsync();
                        response.draw = pageNo;
                        response.Code = "0";
                        response.Message = "No Error";
                        return response;

                }

                response.recordsTotal = _context.Item?.Count();
                response.recordsFiltered = response.recordsTotal;
                response.data = await _context.Item?.Include(x => x.ItemsType).Include(x => x.ItemsGroup).
                                Skip(index).Take(count).ToListAsync();
                response.draw = pageNo;
                response.Code = "0";
                response.Message = "No Error";
                return Ok(response);
            }
            catch (Exception exp)
            {
                response.Code = "1";
                response.Message = exp.Message + "\n" + exp.StackTrace;
            }
            return response;

        }

        // PUT: api/Items/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutItems(long id, Items items)
        {
            if (id != items.ItemID)
            {
                return BadRequest();
            }

            _context.Entry(items).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemsExists(id))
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

        // POST: api/Items
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Items>> PostItems(Items items)
        {
            _context.Item.Add(items);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetItems", new { id = items.ItemID }, items);
        }

        // DELETE: api/Items/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItems(long id)
        {
            var items = await _context.Item.FindAsync(id);
            if (items == null)
            {
                return NotFound();
            }

            _context.Item.Remove(items);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ItemsExists(long id)
        {
            return _context.Item.Any(e => e.ItemID == id);
        }
    }
}
