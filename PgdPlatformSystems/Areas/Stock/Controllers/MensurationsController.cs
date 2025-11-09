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
    public class MensurationsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public MensurationsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            _context = context;
        }

        // GET: Stock/Mensurations
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksMensurationsList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.Mensuration.Where(x => x.MensurationName.Contains(searchval)).Count();
                        var data = _context.Mensuration.Where(x => x.MensurationName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Mensurations", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                    case 2:
                        total = _context.Mensuration.Where(l => l.Description.Contains(searchval)).Count();
                        var data2 = _context.Mensuration.Where(l => l.Description.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Mensurations", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data2);
                }
            }
            else
            { 
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Mensuration.Count();
                var data = _context.Mensuration.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "Mensurations", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }


        // GET: Stock/Mensurations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mensurations = await _context.Mensuration
                .FirstOrDefaultAsync(m => m.MensurationID == id);
            if (mensurations == null)
            {
                return NotFound();
            }

            return View(mensurations);
        }

        // GET: Stock/Mensurations/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/Mensurations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MensurationID,MensurationName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] Mensurations mensurations)
        {
            if (ModelState.IsValid)
            {
                mensurations.CreationDate = DateTime.Now;
                _context.Add(mensurations);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(mensurations);
        }

        // GET: Stock/Mensurations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mensurations = await _context.Mensuration.FindAsync(id);
            if (mensurations == null)
            {
                return NotFound();
            }
            return View(mensurations);
        }

        // POST: Stock/Mensurations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MensurationID,MensurationName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] Mensurations mensurations)
        {
            if (id != mensurations.MensurationID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mensurations);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MensurationsExists(mensurations.MensurationID))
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
            return View(mensurations);
        }

        // GET: Stock/Mensurations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mensurations = await _context.Mensuration
                .FirstOrDefaultAsync(m => m.MensurationID == id);
            if (mensurations == null)
            {
                return NotFound();
            }

            return View(mensurations);
        }

        // POST: Stock/Mensurations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mensurations = await _context.Mensuration.FindAsync(id);
            _context.Mensuration.Remove(mensurations);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MensurationsExists(int id)
        {
            return _context.Mensuration.Any(e => e.MensurationID == id);
        }
    }
}
