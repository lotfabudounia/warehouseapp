using EmployeeInfo.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PgdPlatformSystems.Models;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class DriversController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public DriversController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/Drivers
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> StocksDriversList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.Driver.Include(l => l.Car).Include(l => l.CarColor).Include(l => l.Region).Include(l => l.Car.CarCompany).Where(x => x.NationalID.Contains(searchval)).Count();
                        var data = _context.Driver.Include(l => l.Car).Include(l => l.CarColor).Include(l => l.Region).Include(l => l.Car.CarCompany).Where(x => x.NationalID.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Drivers", "/Index", "");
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
                total = _context.Driver.Include(l => l.Car).Include(l => l.CarColor).Include(l => l.Region).Include(l => l.Car.CarCompany).Count();
                var data = _context.Driver.Include(l => l.Car).Include(l => l.CarColor).Include(l => l.Region).Include(l => l.Car.CarCompany).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "Drivers", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View(); 
        }

        // GET: Stock/Drivers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var drivers = await _context.Driver
                .Include(d => d.Car)
                .Include(d => d.CarColor)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (drivers == null)
            {
                return NotFound();
            }

            return View(drivers);
        }

        // GET: Stock/Drivers/Create
        public IActionResult Create()
        {
            ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name");
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name");
            ViewData["RegionId"] = new SelectList(_context.Region, "Id", "Name");
            return View();
        }

        // POST: Stock/Drivers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Drivers drivers)
        {
            if (ModelState.IsValid)
            {
                drivers.CreationDate = DateTime.Now;
                drivers.CreatedBy = User.Identity.GetUserName();
                _context.Add(drivers);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name", drivers.CarID);
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name", drivers.CarColorId);
            ViewData["RegionId"] = new SelectList(_context.Region, "Id", "Name");
            return View(drivers);
        }

        // GET: Stock/Drivers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var drivers = await _context.Driver.FindAsync(id);
            if (drivers == null)
            {
                return NotFound();
            }
            ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name", drivers.Car);
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name", drivers.CarColorId);
            ViewData["RegionId"] = new SelectList(_context.Region, "Id", "Name");
            return View(drivers);
        }

        // POST: Stock/Drivers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,NationalID,AlternateDriverNationalId,RegionId,CarID,CarColorId,PlateNumber,Letter1,Letter2,Letter3,IsActive,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] Drivers drivers)
        {
            if (id != drivers.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(drivers);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DriversExists(drivers.ID))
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
            ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name", drivers.CarID);
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name", drivers.CarColorId);
            ViewData["RegionId"] = new SelectList(_context.Region, "Id", "Name");
            return View(drivers);
        }

        // GET: Stock/Drivers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var drivers = await _context.Driver
                .Include(d => d.Car)
                .Include(d => d.CarColor)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (drivers == null)
            {
                return NotFound();
            }

            return View(drivers);
        }

        // POST: Stock/Drivers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var drivers = await _context.Driver.FindAsync(id);
            _context.Driver.Remove(drivers);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DriversExists(int id)
        {
            return _context.Driver.Any(e => e.ID == id);
        }
    }
}
