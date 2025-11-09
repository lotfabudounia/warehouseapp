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
    public class CarsCompaniesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public CarsCompaniesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/CarsCompanies
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksCarsCompaniesList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.CarCompany.Where(x => x.Name.Contains(searchval)).Count();
                        var data = _context.CarCompany.Where(x => x.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "CarsCompanies", "/Index", "");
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
                total = _context.CarCompany.Count();
                var data = _context.CarCompany.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "CarsCompanies", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }
        // GET: Stock/CarsCompanies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carsCompany = await _context.CarCompany
                .FirstOrDefaultAsync(m => m.ID == id);
            if (carsCompany == null)
            {
                return NotFound();
            }

            return View(carsCompany);
        }

        // GET: Stock/CarsCompanies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/CarsCompanies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Name,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] CarsCompany carsCompany)
        {
            if (ModelState.IsValid)
            {
                _context.Add(carsCompany);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(carsCompany);
        }

        // GET: Stock/CarsCompanies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carsCompany = await _context.CarCompany.FindAsync(id);
            if (carsCompany == null)
            {
                return NotFound();
            }
            return View(carsCompany);
        }

        // POST: Stock/CarsCompanies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Name,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] CarsCompany carsCompany)
        {
            if (id != carsCompany.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(carsCompany);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CarsCompanyExists(carsCompany.ID))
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
            return View(carsCompany);
        }

        // GET: Stock/CarsCompanies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carsCompany = await _context.CarCompany
                .FirstOrDefaultAsync(m => m.ID == id);
            if (carsCompany == null)
            {
                return NotFound();
            }

            return View(carsCompany);
        }

        // POST: Stock/CarsCompanies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var carsCompany = await _context.CarCompany.FindAsync(id);
            _context.CarCompany.Remove(carsCompany);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CarsCompanyExists(int id)
        {
            return _context.CarCompany.Any(e => e.ID == id);
        }
    }
}
