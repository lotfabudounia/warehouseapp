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
    public class WarehouseOfficialTypesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public WarehouseOfficialTypesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            _context = context;
        }

        // GET: Stock/WarehouseOfficialTypes
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksWarehouseOfficialTypeList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.WarehouseOfficialType.Where(x => x.WarehouseOfficialTypeName.Contains(searchval)).Count();
                        var data = _context.WarehouseOfficialType.Where(x => x.WarehouseOfficialTypeName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseOfficialTypes", "/Index", "");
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
                total = _context.WarehouseOfficialType.Count();
                var data = _context.WarehouseOfficialType.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseOfficialTypes", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/WarehouseOfficialTypes/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseOfficialTypes = await _context.WarehouseOfficialType
                .FirstOrDefaultAsync(m => m.WarehouseOfficialTypeID == id);
            if (warehouseOfficialTypes == null)
            {
                return NotFound();
            }

            return View(warehouseOfficialTypes);
        }

        // GET: Stock/WarehouseOfficialTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/WarehouseOfficialTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("WarehouseOfficialTypeID,WarehouseOfficialTypeName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] WarehouseOfficialTypes warehouseOfficialTypes)
        {
            if (ModelState.IsValid)
            {
                warehouseOfficialTypes.CreationDate = DateTime.Now; 
                _context.Add(warehouseOfficialTypes);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(warehouseOfficialTypes);
        }

        // GET: Stock/WarehouseOfficialTypes/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseOfficialTypes = await _context.WarehouseOfficialType.FindAsync(id);
            if (warehouseOfficialTypes == null)
            {
                return NotFound();
            }
            return View(warehouseOfficialTypes);
        }

        // POST: Stock/WarehouseOfficialTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("WarehouseOfficialTypeID,WarehouseOfficialTypeName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] WarehouseOfficialTypes warehouseOfficialTypes)
        {
            if (id != warehouseOfficialTypes.WarehouseOfficialTypeID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(warehouseOfficialTypes);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WarehouseOfficialTypesExists(warehouseOfficialTypes.WarehouseOfficialTypeID))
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
            return View(warehouseOfficialTypes);
        }

        // GET: Stock/WarehouseOfficialTypes/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseOfficialTypes = await _context.WarehouseOfficialType
                .FirstOrDefaultAsync(m => m.WarehouseOfficialTypeID == id);
            if (warehouseOfficialTypes == null)
            {
                return NotFound();
            }

            return View(warehouseOfficialTypes);
        }

        // POST: Stock/WarehouseOfficialTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var warehouseOfficialTypes = await _context.WarehouseOfficialType.FindAsync(id);
            _context.WarehouseOfficialType.Remove(warehouseOfficialTypes);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WarehouseOfficialTypesExists(long id)
        {
            return _context.WarehouseOfficialType.Any(e => e.WarehouseOfficialTypeID == id);
        }
    }
}
