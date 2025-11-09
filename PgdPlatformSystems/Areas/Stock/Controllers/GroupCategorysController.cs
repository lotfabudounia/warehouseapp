using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeInfo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class GroupCategorysController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public GroupCategorysController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/GroupCategorys
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksGroupCategorysList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            string paging;
            int total = 0;
            if (searchText > 0)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                switch (searchText)
                {
                    case 1:
                        total = _context.GroupCategory.Where(x => x.GroupCategoryName.Contains(searchval)).Count();
                        var data = _context.GroupCategory.Where(x => x.GroupCategoryName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "GroupCategorys", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                }
            }
            else
            {


                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.GroupCategory.Count();
                var data = _context.GroupCategory.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "GroupCategorys", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/GroupCategorys/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var groupCategorys = await _context.GroupCategory
                .FirstOrDefaultAsync(m => m.GroupCategoryId == id);
            if (groupCategorys == null)
            {
                return NotFound();
            }

            return View(groupCategorys);
        }

        // GET: Stock/GroupCategorys/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/GroupCategorys/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GroupCategoryId,GroupCategoryName,Code,GroupCategoryName,GroupCategoryName,GroupCategoryName")] GroupCategorys groupCategorys)
        {
            if (ModelState.IsValid)
            { 
                _context.Add(groupCategorys);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(groupCategorys);
        }

        // GET: Stock/GroupCategorys/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var groupCategorys = await _context.GroupCategory.FindAsync(id);
            if (groupCategorys == null)
            {
                return NotFound();
            }
            return View(groupCategorys);
        }

        // POST: Stock/GroupCategorys/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("GroupCategoryId,GroupCategoryName")] GroupCategorys groupCategorys)
        {
            if (id != groupCategorys.GroupCategoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(groupCategorys);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GroupCategorysExists(groupCategorys.GroupCategoryId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(groupCategorys);
        }

        // GET: Stock/GroupCategorys/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var groupCategorys = await _context.GroupCategory
                .FirstOrDefaultAsync(m => m.GroupCategoryId == id);
            if (groupCategorys == null)
            {
                return NotFound();
            }

            return View(groupCategorys);
        }

        // POST: Stock/GroupCategorys/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var groupCategorys = await _context.GroupCategory.FindAsync(id);
            _context.GroupCategory.Remove(groupCategorys);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GroupCategorysExists(int id)
        {
            return _context.GroupCategory.Any(e => e.GroupCategoryId == id);
        }
    }
}
