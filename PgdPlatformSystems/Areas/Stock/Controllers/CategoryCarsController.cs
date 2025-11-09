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
    public class CategoryCarsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public CategoryCarsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/CategoryCars
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> StocksCategoryCarsList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.CategoryCar.Where(x => x.Name.Contains(searchval)).Count();
                        var data = _context.CategoryCar.Where(x => x.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "CategoryCars", "/Index", "");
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
                total = _context.CategoryCar.Count();
                var data = _context.CategoryCar.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "CategoryCars", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/CategoryCars/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoryCars = await _context.CategoryCar
                .FirstOrDefaultAsync(m => m.ID == id);
            if (categoryCars == null)
            {
                return NotFound();
            }

            return View(categoryCars);
        }

        // GET: Stock/CategoryCars/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/CategoryCars/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Name")] CategoryCars categoryCars)
        {
            if (ModelState.IsValid)
            {
                _context.Add(categoryCars);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoryCars);
        }

        // GET: Stock/CategoryCars/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoryCars = await _context.CategoryCar.FindAsync(id);
            if (categoryCars == null)
            {
                return NotFound();
            }
            return View(categoryCars);
        }

        // POST: Stock/CategoryCars/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Name")] CategoryCars categoryCars)
        {
            if (id != categoryCars.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoryCars);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryCarsExists(categoryCars.ID))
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
            return View(categoryCars);
        }

        // GET: Stock/CategoryCars/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoryCars = await _context.CategoryCar
                .FirstOrDefaultAsync(m => m.ID == id);
            if (categoryCars == null)
            {
                return NotFound();
            }

            return View(categoryCars);
        }

        // POST: Stock/CategoryCars/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoryCars = await _context.CategoryCar.FindAsync(id);
            _context.CategoryCar.Remove(categoryCars);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoryCarsExists(int id)
        {
            return _context.CategoryCar.Any(e => e.ID == id);
        }
    }
}
