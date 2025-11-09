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
    public class ItemsTypesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public ItemsTypesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            _context = context;
        }

        // GET: Stock/ItemsTypes
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksItemsTypesList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.ItemsType.Where(x => x.Name.Contains(searchval)).Count();
                        var data = _context.ItemsType.Where(x => x.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "ItemsTypes", "/Index", "");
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
                total = _context.ItemsType.Count();
                var data = _context.ItemsType.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "ItemsTypes", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/ItemsTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemsTypes = await _context.ItemsType
                .FirstOrDefaultAsync(m => m.Id == id);
            if (itemsTypes == null)
            {
                return NotFound();
            }

            return View(itemsTypes);
        }

        // GET: Stock/ItemsTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/ItemsTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,NameEn,Order")] ItemsTypes itemsTypes)
        {
            if (ModelState.IsValid)
            {
                _context.Add(itemsTypes);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(itemsTypes);
        }

        // GET: Stock/ItemsTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemsTypes = await _context.ItemsType.FindAsync(id);
            if (itemsTypes == null)
            {
                return NotFound();
            }
            return View(itemsTypes);
        }

        // POST: Stock/ItemsTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,NameEn,Order")] ItemsTypes itemsTypes)
        {
            if (id != itemsTypes.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(itemsTypes);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ItemsTypesExists(itemsTypes.Id))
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
            return View(itemsTypes);
        }

        // GET: Stock/ItemsTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemsTypes = await _context.ItemsType
                .FirstOrDefaultAsync(m => m.Id == id);
            if (itemsTypes == null)
            {
                return NotFound();
            }

            return View(itemsTypes);
        }

        // POST: Stock/ItemsTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var itemsTypes = await _context.ItemsType.FindAsync(id);
            _context.ItemsType.Remove(itemsTypes);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ItemsTypesExists(int id)
        {
            return _context.ItemsType.Any(e => e.Id == id);
        }
    }
}
