using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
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
    public class WarehouseOfficialsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public WarehouseOfficialsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/WarehouseOfficials
       // [ClaimRequirement(ClaimTypes.Role, "Settings.WarehouseOfficials")]
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }
         
        public JsonResult CheckwarehouseOfficial(string HR_EMP_id, int warehouseOfficialTypeID,int warehouseID,string startDateH,string endDateH,bool active)
        {
            var data = _context.WarehouseOfficial.Where(a => a.WarehouseID == warehouseID && a.WarehouseOfficialTypeID == warehouseOfficialTypeID && a.HR_EMP_ID == HR_EMP_id && a.Active == true).Count();
            var data2 = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == HR_EMP_id && a.Active == true).Count();

            var success = 1;
             
            

            if (data > 0)
            {
                success = 3;
            }

            if (success == 1)
            {
                WarehouseOfficials WarehouseOfficial = new WarehouseOfficials();
                if (startDateH != null && startDateH != "")
                {
                    WarehouseOfficial.StartDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(startDateH));
                    WarehouseOfficial.StartDateH = startDateH;
                }
                if (endDateH != null && endDateH != "")
                {
                    WarehouseOfficial.EndDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(endDateH));
                    WarehouseOfficial.EndDateH = endDateH;
                }
                WarehouseOfficial.HR_EMP_ID = HR_EMP_id;
                WarehouseOfficial.WarehouseOfficialTypeID = warehouseOfficialTypeID;
                WarehouseOfficial.WarehouseID = warehouseID;
                WarehouseOfficial.Active = active;
                WarehouseOfficial.CreationDate = DateTime.Now;
                WarehouseOfficial.CreatedBy = User.Identity.GetUserName();
                try {
                    _context.Add(WarehouseOfficial);
                    _context.SaveChangesAsync();
                }
                catch(Exception e)
                {

                }
                
            }
             
            return Json(new { success });
        }

        public JsonResult GetEmployeeInfo(string ID)
        {
            var Data = _context.HR_Employees.Where(a => a.nationalid == ID);

            return Json(Data);
        }

        public async Task<IActionResult> StocksWarehouseOfficialsList(int Pages, int Takes, int searchText, string searchval)
        {

            //int hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();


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
                        total = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.WarehouseName.Contains(searchval)).Count();
                        var data = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.WarehouseName.Contains(searchval)).Skip(skip).Take(Takes).ToList();

                        //if (hrmjrstid != 1)
                        //{
                        //    total = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.HR_MJR_ST_ID == hrmjrstid && x.Warehouse.WarehouseName.Contains(searchval)).Count();
                        //    data = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.HR_MJR_ST_ID == hrmjrstid && x.Warehouse.WarehouseName.Contains(searchval)).Skip(skip).Take(Takes).ToList();
                        //} 
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseOfficials", "/Index", "");
                        ViewBag.Paging = paging;

                        foreach (var item in data)
                        {
                            var HR_Employee = _context.HR_Employees.Where(a => a.nationalid == item.HR_EMP_ID).FirstOrDefault();
                            item.EmployeeName = HR_Employee.name;
                            item.LevelName = HR_Employee.hrgrdname;
                        }

                        return View(data);
                    case 2: 
                        total = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.WarehouseOfficialType.WarehouseOfficialTypeName.Contains(searchval)).Count();
                        var data2 = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.WarehouseOfficialType.WarehouseOfficialTypeName.Contains(searchval)).Skip(skip).Take(Takes).ToList();
                        
                        //if (hrmjrstid != 1)
                        //{
                        //    total = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.HR_MJR_ST_ID == hrmjrstid && x.WarehouseOfficialType.WarehouseOfficialTypeName.Contains(searchval)).Count();
                        //    data2 = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.HR_MJR_ST_ID == hrmjrstid && x.WarehouseOfficialType.WarehouseOfficialTypeName.Contains(searchval)).Skip(skip).Take(Takes).ToList();
                        //}

                        paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseOfficials", "/Index", "");
                        ViewBag.Paging = paging;
                        foreach (var item in data2)
                        {
                            var HR_Employee = _context.HR_Employees.Where(a => a.nationalid == item.HR_EMP_ID).FirstOrDefault();
                            item.EmployeeName = HR_Employee.name;
                            item.LevelName = HR_Employee.hrgrdname;
                        }
                        return View(data2);
                    case 3: 
                        total = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.HR_EMP_ID.Contains(searchval)).Count();
                        var data3 = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.HR_EMP_ID.Contains(searchval)).Skip(skip).Take(Takes).ToList();
                        //if (hrmjrstid != 1)
                        //{
                        //    total = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.HR_MJR_ST_ID == hrmjrstid && x.HR_EMP_ID.Contains(searchval)).Count();
                        //    data3 = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.HR_MJR_ST_ID == hrmjrstid && x.HR_EMP_ID.Contains(searchval)).Skip(skip).Take(Takes).ToList();
                        //}
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseOfficials", "/Index", "");
                        ViewBag.Paging = paging;
                        foreach (var item in data3)
                        {
                            var HR_Employee = _context.HR_Employees.Where(a => a.nationalid == item.HR_EMP_ID).FirstOrDefault();
                            item.EmployeeName = HR_Employee.name;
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
                 
                total = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Count();
                var data = await _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Skip(skip).Take(Takes).ToListAsync();
                //if (hrmjrstid != 1)
                //{
                //    total = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.HR_MJR_ST_ID == hrmjrstid).Count();
                //    data = _context.WarehouseOfficial.Include(t => t.Warehouse).Include(t => t.WarehouseOfficialType).Where(x => x.Warehouse.HR_MJR_ST_ID == hrmjrstid).Skip(skip).Take(Takes).ToList();
                //}
                foreach (var item in data)
                {
                    try
                    {
                        if(item.HR_EMP_ID != null)
                        {
                            var HR_Employee = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(item.HR_EMP_ID, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();
                            item.EmployeeName = HR_Employee.name;
                            item.LevelName = HR_Employee.hrgrdname;
                        } 
                    }
                    catch(Exception e)
                    {
                        var s = e;
                    } 
                }
                paging = pg.Pagination(total, Pages, Takes, offset, "", "WarehouseOfficials", "/Index", "");
                ViewBag.Paging = paging;
                
                return View(data);
            }
            return View();

        }
        // GET: Stock/WarehouseOfficials/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            ViewData["WarehouseOfficialTypeID"] = new SelectList(_context.WarehouseOfficialType, "WarehouseOfficialTypeID", "WarehouseOfficialTypeName");
            var warehouseOfficials = await _context.WarehouseOfficial
                .Include(w => w.Warehouse)
                .Include(w => w.WarehouseOfficialType)
                .FirstOrDefaultAsync(m => m.WarehouseOfficialID == id);
            if (warehouseOfficials == null)
            {
                return NotFound();
            }

            return View(warehouseOfficials);
        }

        public JsonResult GetWarehouse(int Id)
        {
            if (Id == 0)
                return Json(false);

              //var ranks = _context.Warehouse.Where(y => y.HR_MJR_ST_ID == Id && y.IsActive == true && y.WarehouseNatureID == 2).Select(c => new
            var ranks = _context.Warehouse.Where(y => y.HR_MJR_ST_ID == Id && y.IsActive == true ).Select(c => new
            {
                ID = c.WarehouseID,
                Text = c.WarehouseName
            });


            return Json(ranks);
        }

        public JsonResult GetMJR_STID()
        {
            var ranks = _context.HR_MJR_STS.Where(y => y.IsVisible == true).Select(c => new
            {
                ID = c.HR_MJR_ST_ID,
                Text = c.Sec_unt_Nm
            });
            int hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            if (User.Identity.GetUserName() == "1111111111" || hrmjrstid == 25)
            {
                  ranks = _context.HR_MJR_STS.Where(y => y.IsVisible == true ).Select(c => new
                {
                    ID = c.HR_MJR_ST_ID,
                    Text = c.Sec_unt_Nm
                });
            }
            else
            {
                ranks = _context.HR_MJR_STS.Where(y => y.IsVisible == true && y.HR_MJR_ST_ID == hrmjrstid).Select(c => new
                {
                    ID = c.HR_MJR_ST_ID,
                    Text = c.Sec_unt_Nm
                });
            }          

            return Json(ranks);
        }

        public JsonResult GetMJR_STIDAll()
        {
             
            var ranks = _context.HR_MJR_STS.Where(y => y.IsVisible == true && y.HR_MJR_ST_ID != 22).Select(c => new
            {
                ID = c.HR_MJR_ST_ID,
                Text = c.Sec_unt_Nm
            }); 
            return Json(ranks);
        }

        // GET: Stock/WarehouseOfficials/Create
        //[ClaimRequirement(ClaimTypes.Role, "Settings.WarehouseOfficials")]
        public IActionResult Create()
        {
            //ViewData["HR_MJR_STSID"] = new SelectList(_context.HR_MJR_STS, "STP_ST_ID", "Sec_unt_Nm");
            //ViewData["WarehouseID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            ViewData["WarehouseOfficialTypeID"] = new SelectList(_context.WarehouseOfficialType, "WarehouseOfficialTypeID", "WarehouseOfficialTypeName");
            return View();
        }

        // POST: Stock/WarehouseOfficials/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("WarehouseOfficialID,WarehouseID,HR_EMP_ID,WarehouseOfficialTypeID,StartDateG,EndDateG,StartDateH,EndDateH,Active,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] WarehouseOfficials warehouseOfficials)
        {
            if (ModelState.IsValid)
            {
                if (warehouseOfficials.StartDateH != null && warehouseOfficials.StartDateH != "")
                {
                    warehouseOfficials.StartDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(warehouseOfficials.StartDateH));
                }
                if (warehouseOfficials.EndDateH != null && warehouseOfficials.EndDateH != "")
                {
                    warehouseOfficials.EndDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(warehouseOfficials.EndDateH));
                }
                warehouseOfficials.CreationDate = DateTime.Now;
                warehouseOfficials.CreatedBy = User.Identity.GetUserName();
                _context.Add(warehouseOfficials);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["WarehouseID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", warehouseOfficials.WarehouseID);
            ViewData["WarehouseOfficialTypeID"] = new SelectList(_context.WarehouseOfficialType, "WarehouseOfficialTypeID", "WarehouseOfficialTypeName", warehouseOfficials.WarehouseOfficialTypeID);
            TempData["Message"] = "تم حفظ البيانات بنجاح"; 
            return View(warehouseOfficials);
        }

        // GET: Stock/WarehouseOfficials/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseOfficials = await _context.WarehouseOfficial.FindAsync(id);
            if (warehouseOfficials == null)
            {
                return NotFound();
            }

            var HR_Employee =  _context.HR_Employees.Where(a => a.nationalid == warehouseOfficials.HR_EMP_ID).FirstOrDefault(); 
            warehouseOfficials.EmployeeName = HR_Employee.name;
            warehouseOfficials.LevelName = HR_Employee.hrgrdname;
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", warehouseOfficials.WarehouseID);
            ViewData["WarehouseOfficialTypeID"] = new SelectList(_context.WarehouseOfficialType, "WarehouseOfficialTypeID", "WarehouseOfficialTypeName", warehouseOfficials.WarehouseOfficialTypeID);
            return View(warehouseOfficials);
        }

        // POST: Stock/WarehouseOfficials/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("WarehouseOfficialID,WarehouseID,HR_EMP_ID,WarehouseOfficialTypeID,StartDateG,EndDateG,StartDateH,EndDateH,Active,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] WarehouseOfficials warehouseOfficials)
        {
            if (id != warehouseOfficials.WarehouseOfficialID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(warehouseOfficials);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WarehouseOfficialsExists(warehouseOfficials.WarehouseOfficialID))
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
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", warehouseOfficials.WarehouseID);
            ViewData["WarehouseOfficialTypeID"] = new SelectList(_context.WarehouseOfficialType, "WarehouseOfficialTypeID", "WarehouseOfficialTypeName", warehouseOfficials.WarehouseOfficialTypeID);
            return View(warehouseOfficials);
        }


        public async Task<IActionResult> DeleteWarehouseOfficials(int WarehouseOfficialsID)
        {
            var success = 1;
            if (WarehouseOfficialsID == null)
            {
                success = 2;
            }

            var warehouseOfficials = await _context.WarehouseOfficial 
                .FirstOrDefaultAsync(m => m.WarehouseOfficialID == WarehouseOfficialsID);

            if (warehouseOfficials == null)
            {
                success = 2;
            }
            else
            {
                _context.WarehouseOfficial.Remove(warehouseOfficials);
                await _context.SaveChangesAsync();
            }
             
            return Json(new { success });
        }

        // GET: Stock/WarehouseOfficials/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouseOfficials = await _context.WarehouseOfficial
                .Include(w => w.Warehouse)
                .Include(w => w.WarehouseOfficialType)
                .FirstOrDefaultAsync(m => m.WarehouseOfficialID == id);
            if (warehouseOfficials == null)
            {
                return NotFound();
            }

            return View(warehouseOfficials);
        }

        // POST: Stock/WarehouseOfficials/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var warehouseOfficials = await _context.WarehouseOfficial.FindAsync(id);
            _context.WarehouseOfficial.Remove(warehouseOfficials);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WarehouseOfficialsExists(long id)
        {
            return _context.WarehouseOfficial.Any(e => e.WarehouseOfficialID == id);
        }
    }
}
