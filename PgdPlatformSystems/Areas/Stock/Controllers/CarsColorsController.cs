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
    public class CarsColorsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public CarsColorsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/CarsColors
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksCarsColorsList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.CarColor.Where(x => x.Name.Contains(searchval)).Count();
                        var data = _context.CarColor.Where(x => x.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "CarsColors", "/Index", "");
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
                total = _context.CarColor.Count();
                var data = _context.CarColor.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "CarsColors", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/CarsColors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carsColor = await _context.CarColor
                .FirstOrDefaultAsync(m => m.ID == id);
            if (carsColor == null)
            {
                return NotFound();
            }

            return View(carsColor);
        }

        // GET: Stock/CarsColors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/CarsColors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Name")] CarsColor carsColor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(carsColor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(carsColor);
        }

        // GET: Stock/CarsColors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carsColor = await _context.CarColor.FindAsync(id);
            if (carsColor == null)
            {
                return NotFound();
            }
            return View(carsColor);
        }

        // POST: Stock/CarsColors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Name")] CarsColor carsColor)
        {
            if (id != carsColor.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(carsColor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CarsColorExists(carsColor.ID))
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
            return View(carsColor);
        }

        // GET: Stock/CarsColors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carsColor = await _context.CarColor
                .FirstOrDefaultAsync(m => m.ID == id);
            if (carsColor == null)
            {
                return NotFound();
            }

            return View(carsColor);
        }

        // POST: Stock/CarsColors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var carsColor = await _context.CarColor.FindAsync(id);
            _context.CarColor.Remove(carsColor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CarsColorExists(int id)
        {
            return _context.CarColor.Any(e => e.ID == id);
        }
    }
}
