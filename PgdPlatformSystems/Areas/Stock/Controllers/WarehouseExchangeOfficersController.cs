using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeInfo.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PgdPlatformSystems.Models;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class WarehouseExchangeOfficersController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public WarehouseExchangeOfficersController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        // GET: Stock/WarehouseExchangeOfficers
        //public async Task<IActionResult> Index()
        //{
        //    var stocksDbContext = _context.WarehouseExchangeOfficer.Include(w => w.SupplyDepartments).Include(w => w.Warehouses);
        //    return View(await stocksDbContext.ToListAsync());
        //}


        public async Task<IActionResult> StocksWarehouseExchangeOfficersList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.WarehouseExchangeOfficer.Include(t => t.Warehouses).Include(t => t.SupplyDepartments).Where(x => x.Warehouses.WarehouseName.Contains(searchval)).Count();
                        var data = _context.WarehouseExchangeOfficer.Include(t => t.Warehouses).Include(t => t.SupplyDepartments).Where(x => x.Warehouses.WarehouseName.Contains(searchval)).Skip(skip).Take(Takes).ToList();
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseExchangeOfficers", "/Index", "");
                        ViewBag.Paging = paging;

                        foreach (var item in data)
                        {
                            var HR_Employee = _context.HR_Employees.Where(a => a.nationalid == item.NationalID).FirstOrDefault();
                            item.FullName = HR_Employee.name;
                            item.LevelName = HR_Employee.hrgrdname;
                        }

                        return View(data);
                    case 2:
                        total = _context.WarehouseExchangeOfficer.Include(t => t.Warehouses).Include(t => t.SupplyDepartments).Where(x => x.SupplyDepartments.Name.Contains(searchval)).Count();
                        var data2 = _context.WarehouseExchangeOfficer.Include(t => t.Warehouses).Include(t => t.SupplyDepartments).Where(x => x.SupplyDepartments.Name.Contains(searchval)).Skip(skip).Take(Takes).ToList();
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseExchangeOfficers", "/Index", "");
                        ViewBag.Paging = paging;
                        foreach (var item in data2)
                        {
                            var HR_Employee = _context.HR_Employees.Where(a => a.nationalid == item.NationalID).FirstOrDefault();
                            item.FullName = HR_Employee.name;
                            item.LevelName = HR_Employee.hrgrdname;
                        }
                        return View(data2);
                    case 3:
                        total = _context.WarehouseExchangeOfficer.Include(t => t.Warehouses).Include(t => t.SupplyDepartments).Where(x => x.NationalID.Contains(searchval)).Count();
                        var data3 = _context.WarehouseExchangeOfficer.Include(t => t.Warehouses).Include(t => t.SupplyDepartments).Where(x => x.NationalID.Contains(searchval)).Skip(skip).Take(Takes).ToList();
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseExchangeOfficers", "/Index", "");
                        ViewBag.Paging = paging;
                        foreach (var item in data3)
                        {
                            var HR_Employee = _context.HR_Employees.Where(a => a.nationalid == item.NationalID).FirstOrDefault();
                            item.FullName = HR_Employee.name;
                            item.LevelName = HR_Employee.hrgrdname;
                        }
                        return View(data3);
                }
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.WarehouseExchangeOfficer.Include(t => t.Warehouses).Include(t => t.SupplyDepartments).Count();
                var data = await _context.WarehouseExchangeOfficer.Include(t => t.Warehouses).Include(t => t.SupplyDepartments).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    var HR_Employee = _context.HR_Employees.Where(a => a.nationalid == item.NationalID).FirstOrDefault();
                    item.FullName = HR_Employee.name;
                    item.LevelName = HR_Employee.hrgrdname;
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseExchangeOfficers", "/Index", "");
                ViewBag.Paging = paging;

                return View(data);
            }
            return View();

        }


        public JsonResult CheckwarehouseExchangeOfficial(string NationalID, int SupplyDepartmentId, int warehouseID, bool active)
        {
            var data = _context.WarehouseExchangeOfficer.Where(a => a.WarehousesId == warehouseID && a.SupplyDepartmentId == SupplyDepartmentId && a.NationalID == NationalID).Count();

            var success = 1;
            if (data > 0)
            {
                success = 2;
            }

            if (success == 1)
            {
                WarehouseExchangeOfficer AddWarehouseExchangeOfficer = new WarehouseExchangeOfficer();
                AddWarehouseExchangeOfficer.NationalID = NationalID;
                AddWarehouseExchangeOfficer.SupplyDepartmentId = SupplyDepartmentId;
                AddWarehouseExchangeOfficer.WarehousesId = warehouseID;
                AddWarehouseExchangeOfficer.Active = active;
                AddWarehouseExchangeOfficer.CreationDate = DateTime.Now;
                AddWarehouseExchangeOfficer.CreatedBy = User.Identity.GetUserName();
                try
                {
                    _context.Add(AddWarehouseExchangeOfficer);
                    _context.SaveChangesAsync();
                }
                catch (Exception e)
                {

                }

            }

            return Json(new { success });
        }

        public JsonResult CheckwarehouseExchangeOfficialUpdate(int ID, string NationalID, int SupplyDepartmentId, int warehouseID, bool active)
        {
            var data = _context.WarehouseExchangeOfficer.Where(a => a.ID == ID).FirstOrDefault();


            WarehouseExchangeOfficer AddWarehouseExchangeOfficer = new WarehouseExchangeOfficer();
            data.NationalID = NationalID;
            data.SupplyDepartmentId = SupplyDepartmentId;
            data.WarehousesId = warehouseID;
            data.Active = active;
            data.ModifiedDate = DateTime.Now;
            data.ModifiedBy = User.Identity.GetUserName();

            _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }

        // GET: Stock/WarehouseExchangeOfficers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseExchangeOfficer = await _context.WarehouseExchangeOfficer
                .Include(w => w.SupplyDepartments)
                .Include(w => w.Warehouses)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (warehouseExchangeOfficer == null)
            {
                return NotFound();
            }

            return View(warehouseExchangeOfficer);
        }

        // GET: Stock/WarehouseExchangeOfficers/Create
        public IActionResult Create()
        {
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");
            ViewData["WarehousesId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            return View();
        }

        // POST: Stock/WarehouseExchangeOfficers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WarehouseExchangeOfficer warehouseExchangeOfficer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(warehouseExchangeOfficer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "ID", warehouseExchangeOfficer.SupplyDepartmentId);
            ViewData["WarehousesId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", warehouseExchangeOfficer.WarehousesId);
            return View(warehouseExchangeOfficer);
        }

        // GET: Stock/WarehouseExchangeOfficers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseExchangeOfficer = await _context.WarehouseExchangeOfficer.FindAsync(id);
            if (warehouseExchangeOfficer == null)
            {
                return NotFound();
            }
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name", warehouseExchangeOfficer.SupplyDepartmentId);
            ViewData["WarehousesId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", warehouseExchangeOfficer.WarehousesId);
            return View(warehouseExchangeOfficer);
        }

        // POST: Stock/WarehouseExchangeOfficers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,WarehousesId,SupplyDepartmentId,NationalID,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] WarehouseExchangeOfficer warehouseExchangeOfficer)
        {
            if (id != warehouseExchangeOfficer.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(warehouseExchangeOfficer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WarehouseExchangeOfficerExists(warehouseExchangeOfficer.ID))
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
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "ID", warehouseExchangeOfficer.SupplyDepartmentId);
            ViewData["WarehousesId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", warehouseExchangeOfficer.WarehousesId);
            return View(warehouseExchangeOfficer);
        }

        // GET: Stock/WarehouseExchangeOfficers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseExchangeOfficer = await _context.WarehouseExchangeOfficer
                .Include(w => w.SupplyDepartments)
                .Include(w => w.Warehouses)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (warehouseExchangeOfficer == null)
            {
                return NotFound();
            }

            return View(warehouseExchangeOfficer);
        }

        // POST: Stock/WarehouseExchangeOfficers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var warehouseExchangeOfficer = await _context.WarehouseExchangeOfficer.FindAsync(id);
            _context.WarehouseExchangeOfficer.Remove(warehouseExchangeOfficer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WarehouseExchangeOfficerExists(int id)
        {
            return _context.WarehouseExchangeOfficer.Any(e => e.ID == id);
        }
    }
}
