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
using PgdPlatformSystems.Services;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class WarehousesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public WarehousesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/Warehouses
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public JsonResult GetPrisonByID(int Id)
        {
            if (Id == 0)
                return Json(false);


            var STP_PRSN_ID = _context.Warehouse.Where(a => a.WarehouseID == Id).FirstOrDefault();
            var PRNT_PRISN_ID = _context.STP_PRISN_VW.Where(x => x.STP_PRISN_ID == STP_PRSN_ID.PRISN_ID).Select(x => x.PRNT_PRISN_ID).FirstOrDefault();

            var STP_PRSN = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_PRSN_ID.Stp_ST_ID).FirstOrDefault();

            if (STP_PRSN_ID.PRISN_ID == 0)
            {
                var ranks = _context.STP_PRISN_VW.Where(y => y.PRNT_PRISN_ID == STP_PRSN.STP_PRISN_ID && y.active == true).Select(c => new
                {
                    ID = c.STP_PRISN_ID,
                    Text = c.NM_A,
                    Selectid = 0
                });

                return Json(ranks);
            }
            else
            {
                var ranks = _context.STP_PRISN_VW.Where(y => y.PRNT_PRISN_ID == PRNT_PRISN_ID && y.active == true).Select(c => new
                {
                    ID = c.STP_PRISN_ID,
                    Text = c.NM_A,
                    Selectid = STP_PRSN_ID.PRISN_ID
                });

                return Json(ranks);
            }
        }

        public JsonResult GetPrison(int Id)
        {
            if (Id == 0)
                return Json(false);

            var STP_PRSN = _context.STP_STVW.Where(a => a.STP_ST_ID == Id).FirstOrDefault();

            var ranks = _context.STP_PRISN_VW.Where(y => y.PRNT_PRISN_ID == STP_PRSN.STP_PRISN_ID && y.active == true).Select(c => new
            {
                ID = c.STP_PRISN_ID,
                Text = c.NM_A
            });


            return Json(ranks);
        }

        public JsonResult GetCity(int Id)
        {
            if (Id == 0)
                return Json(false);

            int HR_MJR_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == Id).Select(a => a.HR_MJR_ST_ID).FirstOrDefault();


            int RegionID = _context.Region.Where(a => a.MJR_ST_Code == HR_MJR_ST_ID).Select(a => a.Id).FirstOrDefault();

            var ranks = _context.City.Where(y => y.RegionID == RegionID).Select(c => new
            {
                ID = c.ID,
                Text = c.NameAr
            });


            return Json(ranks);
        }

        public async Task<IActionResult> StocksWarehousesList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            string paging;
            int total = 0;

           // SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });
            //var SHAMELWarehouses = SHAMELFetchData.GetWarehouses().Count();

            if (searchText > 0)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                switch (searchText)
                {
                    case 1:
                        total = _context.Warehouse.Include(t => t.City).Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.WarehouseName.Contains(searchval)).Count();
                        var data = _context.Warehouse.Include(t => t.City).Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.WarehouseName.Contains(searchval)).Skip(skip).Take(Takes).ToList();


                        foreach (var item in data)
                        {
                            item.Stp_ST_Name = _context.STP_STVW.Where(a => a.STP_ST_ID == item.Stp_ST_ID).Select(i => i.NM_A).FirstOrDefault();
                            item.HR_MJR_ST_Name = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == item.HR_MJR_ST_ID).Select(i => i.Sec_unt_Nm).FirstOrDefault();
                            if (item.PRISN_ID != 0)
                            {
                                item.PRISN_Name = _context.STP_PRISN_VW.Where(a => a.STP_PRISN_ID == item.PRISN_ID).Select(i => i.NM_A).FirstOrDefault();
                            }
                            item.FalgSHAMEL = true;
                            //if (SHAMELWarehouses > 0)
                            //{
                            //    item.FalgSHAMEL = true;
                            //}
                            //else
                            //{
                            //    item.FalgSHAMEL = false;
                            //}
                        }

                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Warehouses", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                    case 2:
                        total = _context.Warehouse.Include(t => t.City).Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Stp_ST_Name.Contains(searchval)).Count();
                        var data2 = _context.Warehouse.Include(t => t.City).Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Where(x => x.Stp_ST_Name.Contains(searchval)).Skip(skip).Take(Takes).ToList();

                        foreach (var item in data2)
                        {
                            item.Stp_ST_Name = _context.STP_STVW.Where(a => a.STP_ST_ID == item.Stp_ST_ID).Select(i => i.NM_A).FirstOrDefault();
                            item.HR_MJR_ST_Name = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == item.HR_MJR_ST_ID).Select(i => i.Sec_unt_Nm).FirstOrDefault();
                            if (item.PRISN_ID != 0)
                            {
                                item.PRISN_Name = _context.STP_PRISN_VW.Where(a => a.STP_PRISN_ID == item.PRISN_ID).Select(i => i.NM_A).FirstOrDefault();
                            }
                            item.FalgSHAMEL = true;
                            //if (SHAMELWarehouses > 0)
                            //{
                            //    item.FalgSHAMEL = true;
                            //}
                            //else
                            //{
                            //    item.FalgSHAMEL = false;
                            //}
                        }

                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Warehouses", "/Index", "");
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
                total = _context.Warehouse.Include(t => t.City).Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Count();
                var data = _context.Warehouse.Include(t => t.City).Include(t => t.WarehousesCategory).Include(t => t.WarehouseNature).Skip(skip).Take(Takes).ToList();
                foreach (var item in data)
                {
                    if (item.Stp_ST_ID != 0 && item.Stp_ST_ID != null)
                    {
                        item.Stp_ST_Name = _context.STP_STVW.Where(a => a.STP_ST_ID == item.Stp_ST_ID).Select(i => i.NM_A).FirstOrDefault();
                    }
                    if (item.HR_MJR_ST_ID != 0 && item.HR_MJR_ST_ID != null)
                    {
                        item.HR_MJR_ST_Name = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == item.HR_MJR_ST_ID).Select(i => i.Sec_unt_Nm).FirstOrDefault();
                    }
                    if (item.PRISN_ID != 0)
                    {
                        item.PRISN_Name = _context.STP_PRISN_VW.Where(a => a.STP_PRISN_ID == item.PRISN_ID).Select(i => i.NM_A).FirstOrDefault();
                    }
                    item.FalgSHAMEL = true;
                    //if (SHAMELWarehouses > 0)
                    //{
                    //    item.FalgSHAMEL = true;
                    //}
                    //else
                    //{
                    //    item.FalgSHAMEL = false;
                    //}
                }

                paging = pg.Pagination(total, Pages, Takes, offset, "", "Warehouses", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/Warehouses/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            //ViewData["RegionID"] = new SelectList(_context.Region, "Id", "Name");
            ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => a.PRNT_ST_ID ==12928 && a.VSBL == true &&  ( a.HR_MJR_ST_ID != 25 && a.HR_MJR_ST_ID != -1) ), "STP_ST_ID", "NM_A");
            ViewData["WarehouseNatureID"] = new SelectList(_context.WarehouseNature, "WarehouseNatureID", "WarehouseNatureName");
            ViewData["WarehousesCategoryID"] = new SelectList(_context.WarehousesCategory, "WarehousesCategoryID", "WarehousesCategoryName");
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");
            var warehouses = await _context.Warehouse
                .Include(w => w.WarehouseNature)
                .Include(w => w.WarehousesCategory)
                .FirstOrDefaultAsync(m => m.WarehouseID == id);
            if (warehouses == null)
            {
                return NotFound();
            }

            return View(warehouses);
        }

        // GET: Stock/Warehouses/Create
        public IActionResult Create()
        {
            ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => a.PRNT_ST_ID ==12928 && a.VSBL == true && ( a.HR_MJR_ST_ID != 25 && a.HR_MJR_ST_ID != -1)), "STP_ST_ID", "NM_A");
            ViewData["WarehouseNatureID"] = new SelectList(_context.WarehouseNature, "WarehouseNatureID", "WarehouseNatureName");
            ViewData["WarehousesCategoryID"] = new SelectList(_context.WarehousesCategory, "WarehousesCategoryID", "WarehousesCategoryName");
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");
            return View();
        }

        // POST: Stock/Warehouses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Warehouses warehouses)
        {
            if (warehouses.InMain == true)
            {
                warehouses.Stp_ST_ID = 1;
                warehouses.HR_MJR_ST_ID = 1;
            }
            else
            {
                warehouses.HR_MJR_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == warehouses.Stp_ST_ID).Select(a => a.HR_MJR_ST_ID).FirstOrDefault();
            }

            if (ModelState.IsValid)
            {
                warehouses.CreationDate = DateTime.Now;
                _context.Add(warehouses);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => a.PRNT_ST_ID ==12928 && a.VSBL == true && ( a.HR_MJR_ST_ID != 25 && a.HR_MJR_ST_ID != -1)), "STP_ST_ID", "NM_A");
            ViewData["WarehouseNatureID"] = new SelectList(_context.WarehouseNature, "WarehouseNatureID", "WarehouseNatureName", warehouses.WarehouseNatureID);
            ViewData["WarehousesCategoryID"] = new SelectList(_context.WarehousesCategory, "WarehousesCategoryID", "WarehousesCategoryName", warehouses.WarehousesCategoryID);
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name",warehouses.SupplyDepartmentID);
            return View(warehouses);
        }



        public JsonResult SendWaregouse(int? id)
        {
            var warehouses = _context.Warehouse.Include(a => a.WarehousesCategory).Where(x => x.WarehouseID == id).FirstOrDefault();
            var MJR_ST_NAME = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == warehouses.HR_MJR_ST_ID).Select(a => a.Sec_unt_Nm).FirstOrDefault();
            var CityId = _context.City.Where(a => a.ID == warehouses.CityID).Select(a => a.SHAMELID).FirstOrDefault();
            var RegionID = _context.Region.Where(a => a.MJR_ST_Code == warehouses.HR_MJR_ST_ID).Select(a => a.SHAMELId).FirstOrDefault();
            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });


            var GetWarehouse = SHAMELFetchData.GetWarehouses();
            //var GetType = SHAMELFetchData.GetWarehouseTypes();

            var Stat = SHAMELFetchData.AddWareHouse(new()
            {
                WarehouseId = Convert.ToInt32(warehouses.WarehouseID),
                Id = Convert.ToInt32(warehouses.WarehouseID),
                Name = warehouses.WarehouseName,
                TypeId = Convert.ToInt32(warehouses.WarehousesCategory.SHAMELCategoryID),
                BranchId = RegionID,
                CityId = CityId,
                IsOwned = true,
                SubEntityName = MJR_ST_NAME,
            });
            if (Stat == true)
            {
                return Json(new { success = 1 });
            }
            else
            {
                return Json(new { success = 2 });
            }

        }

        // GET: Stock/Warehouses/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var warehouses = await _context.Warehouse
            //    .Include(w => w.WarehouseNature)
            //    .Include(w => w.WarehousesCategory)
            //    .FirstOrDefaultAsync(m => m.WarehouseID == id); 
            var warehouses = await _context.Warehouse.FindAsync(id);
            if (warehouses == null)
            {
                return NotFound();
            }

            if (warehouses.Stp_ST_ID == 0 && warehouses.InMain == false)
            {
                ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => a.PRNT_ST_ID ==12928 && a.VSBL == true && ( a.HR_MJR_ST_ID != 25 && a.HR_MJR_ST_ID != -1)), "STP_ST_ID", "NM_A");
                ViewData["CityID"] = new SelectList(_context.City, "ID", "NameAr");
            }
            else if (warehouses.InMain == true)
            {
                ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => a.PRNT_ST_ID ==12928 && a.VSBL == true && ( a.HR_MJR_ST_ID != 25 && a.HR_MJR_ST_ID != -1)), "STP_ST_ID", "NM_A");
                ViewData["CityID"] = new SelectList(_context.City.Where(x => x.RegionID == 2), "ID", "NameAr", warehouses.CityID);
            }
            else
            {
                ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => a.PRNT_ST_ID ==12928 && a.VSBL == true && ( a.HR_MJR_ST_ID != 25 && a.HR_MJR_ST_ID != -1)), "STP_ST_ID", "NM_A", warehouses.Stp_ST_ID);
                //ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => a.STP_ST_ID == warehouses.Stp_ST_ID), "STP_ST_ID", "NM_A", warehouses.Stp_ST_ID);
                int RegionID = _context.Region.Where(x => x.MJR_ST_Code == warehouses.HR_MJR_ST_ID).Select(x => x.Id).FirstOrDefault();
                ViewData["CityID"] = new SelectList(_context.City.Where(x => x.RegionID == RegionID), "ID", "NameAr", warehouses.CityID);
            }

            ViewData["WarehouseNatureID"] = new SelectList(_context.WarehouseNature, "WarehouseNatureID", "WarehouseNatureName", warehouses.WarehouseNatureID);
            ViewData["WarehousesCategoryID"] = new SelectList(_context.WarehousesCategory, "WarehousesCategoryID", "WarehousesCategoryName", warehouses.WarehousesCategoryID);
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name", warehouses.SupplyDepartmentID);
            return View(warehouses);
        }

        // POST: Stock/Warehouses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, Warehouses warehouses)
        {

            if (warehouses.InMain == true)
            {
                warehouses.Stp_ST_ID = 1;
                warehouses.HR_MJR_ST_ID = 1;
            }
            else
            {
                warehouses.HR_MJR_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == warehouses.Stp_ST_ID).Select(a => a.HR_MJR_ST_ID).FirstOrDefault();
            }

            if (id != warehouses.WarehouseID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(warehouses);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WarehousesExists(warehouses.WarehouseID))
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
            //ViewData["RegionID"] = new SelectList(_context.Region, "Id", "Name", warehouses.RegionID);
            ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => a.PRNT_ST_ID ==12928 && a.VSBL == true && ( a.HR_MJR_ST_ID != 25 && a.HR_MJR_ST_ID != -1)), "STP_ST_ID", "NM_A");
            ViewData["WarehouseNatureID"] = new SelectList(_context.WarehouseNature, "WarehouseNatureID", "WarehouseNatureName", warehouses.WarehouseNatureID);
            ViewData["WarehousesCategoryID"] = new SelectList(_context.WarehousesCategory, "WarehousesCategoryID", "WarehousesCategoryName", warehouses.WarehousesCategoryID);
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name", warehouses.SupplyDepartmentID);
            return View(warehouses);
        }

        // GET: Stock/Warehouses/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouses = await _context.Warehouse
                .Include(w => w.WarehouseNature)
                .Include(w => w.WarehousesCategory)
                .FirstOrDefaultAsync(m => m.WarehouseID == id);
            if (warehouses == null)
            {
                return NotFound();
            }

            return View(warehouses);
        }

        // POST: Stock/Warehouses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var warehouses = await _context.Warehouse.FindAsync(id);
            _context.Warehouse.Remove(warehouses);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WarehousesExists(long id)
        {
            return _context.Warehouse.Any(e => e.WarehouseID == id);
        }
    }
}
