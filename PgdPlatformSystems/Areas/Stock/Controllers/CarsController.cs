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
    public class CarsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public CarsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/Cars
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> StocksCarsList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.Cars.Include(l => l.CarCompany).Include(l => l.CategoryCars).Where(x => x.Name.Contains(searchval)).Count();
                        var data = _context.Cars.Include(l => l.CarCompany).Include(l => l.CategoryCars).Where(x => x.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Cars", "/Index", "");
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
                total = _context.Cars.Include(l => l.CarCompany).Include(l => l.CategoryCars).Count();
                var data = _context.Cars.Include(l => l.CarCompany).Include(l => l.CategoryCars).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "Cars", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/Cars/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            if (id == null)
            {
                return NotFound();
            }

            var cars = await _context.Cars
                .Include(c => c.CarCompany)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (cars == null)
            {
                return NotFound();
            }

            return View(cars);
        }

        // GET: Stock/Cars/Create
        public IActionResult Create()
        {
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            return View();
        }

        // POST: Stock/Cars/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cars cars)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cars);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name", cars.CarCompanyId);
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            return View(cars);
        }

        // GET: Stock/Cars/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cars = await _context.Cars.FindAsync(id);
            if (cars == null)
            {
                return NotFound();
            }
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name", cars.CarCompanyId);
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            return View(cars);
        }

        // POST: Stock/Cars/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,Cars cars)
        {
            if (id != cars.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cars);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CarsExists(cars.ID))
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
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name", cars.CarCompanyId);
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            return View(cars);
        }

        // GET: Stock/Cars/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cars = await _context.Cars
                .Include(c => c.CarCompany)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (cars == null)
            {
                return NotFound();
            }

            return View(cars);
        }

        // POST: Stock/Cars/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cars = await _context.Cars.FindAsync(id);
            _context.Cars.Remove(cars);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CarsExists(int id)
        {
            return _context.Cars.Any(e => e.ID == id);
        }
    }
}
