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
    public class WarehouseNaturesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public WarehouseNaturesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/WarehouseNatures
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksWarehouseNaturesList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.WarehouseNature.Where(x => x.WarehouseNatureName.Contains(searchval)).Count();
                        var data = _context.WarehouseNature.Where(x => x.WarehouseNatureName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseNatures", "/Index", "");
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
                total = _context.WarehouseNature.Count();
                var data = _context.WarehouseNature.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseNatures", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }
        // GET: Stock/WarehouseNatures/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseNatures = await _context.WarehouseNature
                .FirstOrDefaultAsync(m => m.WarehouseNatureID == id);
            if (warehouseNatures == null)
            {
                return NotFound();
            }

            return View(warehouseNatures);
        }

        // GET: Stock/WarehouseNatures/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/WarehouseNatures/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("WarehouseNatureID,WarehouseNatureName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] WarehouseNatures warehouseNatures)
        {
            if (ModelState.IsValid)
            {
                warehouseNatures.CreationDate = DateTime.Now;
                _context.Add(warehouseNatures);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(warehouseNatures);
        }

        // GET: Stock/WarehouseNatures/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseNatures = await _context.WarehouseNature.FindAsync(id);
            if (warehouseNatures == null)
            {
                return NotFound();
            }
            return View(warehouseNatures);
        }

        // POST: Stock/WarehouseNatures/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("WarehouseNatureID,WarehouseNatureName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] WarehouseNatures warehouseNatures)
        {
            if (id != warehouseNatures.WarehouseNatureID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(warehouseNatures);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WarehouseNaturesExists(warehouseNatures.WarehouseNatureID))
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
            return View(warehouseNatures);
        }

        // GET: Stock/WarehouseNatures/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseNatures = await _context.WarehouseNature
                .FirstOrDefaultAsync(m => m.WarehouseNatureID == id);
            if (warehouseNatures == null)
            {
                return NotFound();
            }

            return View(warehouseNatures);
        }

        // POST: Stock/WarehouseNatures/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var warehouseNatures = await _context.WarehouseNature.FindAsync(id);
            _context.WarehouseNature.Remove(warehouseNatures);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WarehouseNaturesExists(long id)
        {
            return _context.WarehouseNature.Any(e => e.WarehouseNatureID == id);
        }
    }
}
