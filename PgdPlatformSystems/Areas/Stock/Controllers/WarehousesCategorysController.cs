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
    public class WarehousesCategorysController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public WarehousesCategorysController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/WarehousesCategorys
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksWarehousesCategorysList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.WarehousesCategory.Where(x => x.WarehousesCategoryName.Contains(searchval)).Count();
                        var data = _context.WarehousesCategory.Where(x => x.WarehousesCategoryName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehousesCategorys", "/Index", "");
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
                total = _context.WarehousesCategory.Count();
                var data = _context.WarehousesCategory.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehousesCategorys", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }
        // GET: Stock/WarehousesCategorys/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehousesCategorys = await _context.WarehousesCategory
                .FirstOrDefaultAsync(m => m.WarehousesCategoryID == id);
            if (warehousesCategorys == null)
            {
                return NotFound();
            }

            return View(warehousesCategorys);
        }

        // GET: Stock/WarehousesCategorys/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/WarehousesCategorys/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("WarehousesCategoryID,WarehousesCategoryName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] WarehousesCategorys warehousesCategorys)
        {
            if (ModelState.IsValid)
            {
                warehousesCategorys.CreationDate = DateTime.Now;
                _context.Add(warehousesCategorys);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(warehousesCategorys);
        }

        // GET: Stock/WarehousesCategorys/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehousesCategorys = await _context.WarehousesCategory.FindAsync(id);
            if (warehousesCategorys == null)
            {
                return NotFound();
            }
            return View(warehousesCategorys);
        }

        // POST: Stock/WarehousesCategorys/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("WarehousesCategoryID,WarehousesCategoryName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] WarehousesCategorys warehousesCategorys)
        {
            if (id != warehousesCategorys.WarehousesCategoryID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(warehousesCategorys);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WarehousesCategorysExists(warehousesCategorys.WarehousesCategoryID))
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
            return View(warehousesCategorys);
        }

        // GET: Stock/WarehousesCategorys/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehousesCategorys = await _context.WarehousesCategory
                .FirstOrDefaultAsync(m => m.WarehousesCategoryID == id);
            if (warehousesCategorys == null)
            {
                return NotFound();
            }

            return View(warehousesCategorys);
        }

        // POST: Stock/WarehousesCategorys/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var warehousesCategorys = await _context.WarehousesCategory.FindAsync(id);
            _context.WarehousesCategory.Remove(warehousesCategorys);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WarehousesCategorysExists(long id)
        {
            return _context.WarehousesCategory.Any(e => e.WarehousesCategoryID == id);
        }
    }
}
