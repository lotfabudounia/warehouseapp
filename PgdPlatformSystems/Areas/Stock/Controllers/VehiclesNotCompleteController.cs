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
using Main.Services.Models;
using Microsoft.AspNet.Identity;
using System.Text.RegularExpressions;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class VehiclesNotCompleteController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public VehiclesNotCompleteController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/Vehicles
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }



        public async Task<IActionResult> StocksVehiclesListNotComplete(int Pages, int Takes, int searchText, string searchval)
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 4 || a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 6)).Select(a => a.WarehouseID).ToArray();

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
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.CarCompany.Name.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) ||
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                     //&& (x.isconfirm != true)
                     )).Count();
                        var data = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.CarCompany.Name.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) ||
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                     //&& (x.isconfirm != true)
                     )).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "VehiclesNotComplete", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                    case 2:
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.VehicleUseTypes.Name.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) ||
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                     //&& (x.isconfirm != true)
                     )).Count();
                        var data5 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.VehicleUseTypes.Name.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) ||
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                    // && (x.isconfirm != true)
                     )).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "VehiclesNotComplete", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data5);
                    case 3:
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.SerialNumber.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) ||
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                    // && (x.isconfirm != true)
                     )).Count();
                        var data2 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.SerialNumber.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) ||
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                    // && (x.isconfirm != true)
                     )).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "VehiclesNotComplete", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data2);
                    case 4:
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.ChassisNumber.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) ||
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                    // && (x.isconfirm != true)
                     )).Count();
                        var data3 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.ChassisNumber.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) ||
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                    // && (x.isconfirm != true)
                     )).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "VehiclesNotComplete", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data3);
                    case 5:
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.PlateNumber == searchval && (WarehouseIDs.Contains(x.WarehouseID) || 
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                    // && (x.isconfirm != true)
                            )).Count();
                        var data4 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor)
                            .Where(x => x.PlateNumber == searchval && (WarehouseIDs.Contains(x.WarehouseID) ||
                            string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                    // && (x.isconfirm != true)
                     )).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "VehiclesNotComplete", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data4);
                }
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).
                    Where(x => (WarehouseIDs.Contains(x.WarehouseID) &&(
                    string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId == 0 ||
                     x.CarCategoryId == 0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3)||
                    string.IsNullOrEmpty(x.SerialNumber)
                    )) //&& (x.isconfirm!=true)
                    ).Count();
                var data4 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).
                    Where(x => (WarehouseIDs.Contains(x.WarehouseID) && (
                    string.IsNullOrEmpty(x.NationalID) ||
                     x.CarColorId==0 ||
                     x.CarCategoryId ==0 ||
                    string.IsNullOrEmpty(x.ChassisNumber) ||
                    string.IsNullOrEmpty(x.PlateNumber) ||
                    string.IsNullOrEmpty(x.Letter1) ||
                    string.IsNullOrEmpty(x.Letter2) ||
                    string.IsNullOrEmpty(x.Letter3) ||
                    string.IsNullOrEmpty(x.LetterE1) ||
                    string.IsNullOrEmpty(x.LetterE2) ||
                    string.IsNullOrEmpty(x.LetterE3) ||
                    string.IsNullOrEmpty(x.SerialNumber)
                    )) //&& (x.isconfirm != true)
                    ).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "VehiclesNotComplete", "/Index", "");
                ViewBag.Paging = paging;
                return View(data4);
            }
            return View();

        }

        public JsonResult GetCars(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.Cars.Include(a => a.CategoryCars).Where(y => y.CarCompanyId == Id).Select(c => new
            {
                ID = c.ID, 
                Text = c.Name + " / " + c.CategoryCars.Name
            });


            return Json(ranks);
        }

        // GET: Stock/Vehicles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.ItemsGroup.Mechanisms == true && a.IsActive == true), "ItemID", "Name");
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["VehiclesStatusId"] = new SelectList(_context.VehiclesStatus, "ID", "Name");
            ViewData["VehicleUseTypeId"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            ViewData["YearsTBId"] = new SelectList(_context.YearsTB, "ID", "Name");
            // ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name");
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name");
            ViewData["id"] = id;

            var vehicles = await _context.Vehicle
                .Include(v => v.CategoryCars)
                .Include(v => v.CarColor)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (vehicles == null)
            {
                return NotFound();
            }

            return View(vehicles);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Details(int id, Vehicles vehicles)
        {
            if (id == null)
            {
                return NotFound();
            }
            var vehicle = await _context.Vehicle.FirstOrDefaultAsync(m => m.ID == id);
            if (vehicle == null)
            {
                return NotFound();
            }
            vehicle.isconfirm = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



        
        public JsonResult ChangeCustdyToEmp(int VehicleID, string NationalIDH)
        {
            var VehicleByID = _context.Vehicle.Include(a => a.CategoryCars).Where(a => a.ID == VehicleID).FirstOrDefault();
            var HR_EmployeByID = _context.HR_Employees.Where(a => a.nationalid == NationalIDH).FirstOrDefault();


            var CustdyOld = _context.Custdys.Where(a => a.VehiclesTableID == VehicleID && a.Active == true && a.IsVehicles == true).FirstOrDefault();

            CustdyOld.Active = false;
            CustdyOld.EndDate = DateTime.Now;
            CustdyOld.ModifiedDate = DateTime.Now;
            CustdyOld.ModifiedBy = User.Identity.GetUserName();

            int ItemsStatusID = 0;
            if (VehicleByID.StatusID == 1)
            {
                ItemsStatusID = 1;
            }
            else if (VehicleByID.StatusID == 2)
            {
                ItemsStatusID = 4;
            }
            else if (VehicleByID.StatusID == 3)
            {
                ItemsStatusID = 3;
            }

            ItemQuantities ItemQuantitie = new ItemQuantities();
            ItemQuantitie.TypeID = 2;
            ItemQuantitie.ItemId = Convert.ToInt32(VehicleByID.ItemID);
            ItemQuantitie.WarehouseID = VehicleByID.WarehouseID;
            ItemQuantitie.NationalID = User.Identity.GetUserName();
            ItemQuantitie.DepartmentID = 0;
            ItemQuantitie.AttributeIds = CustdyOld.AttributeIds;
            ItemQuantitie.AttributeNames = CustdyOld.AttributeNames;
            ItemQuantitie.InternalCode = CustdyOld.InternalCode;
            ItemQuantitie.BarCode = VehicleByID.SerialNumber;
            ItemQuantitie.ItemStatusID = ItemsStatusID;
            ItemQuantitie.TransactionID = VehicleByID.ID;
            ItemQuantitie.InsideQuantity = 0;
            ItemQuantitie.OutsideQuantity = 1;
            ItemQuantitie.CreatedBy = User.Identity.GetUserName();
            ItemQuantitie.CreationDate = DateTime.Now;
            _context.ItemsQuantities.Add(ItemQuantitie);

            Custdy Custdys = new Custdy();
            Custdys.BarCodeInternal = VehicleByID.SerialNumber;
            Custdys.SerialNumber = VehicleByID.SerialNumber;
            Custdys.WarehouseID = 0;
            Custdys.FiscalYear = DateTime.Now.Year.ToString();
            Custdys.NationalID = NationalIDH;
            Custdys.DepartmentID = HR_EmployeByID.stpstid;
            Custdys.ItemID = Convert.ToInt32(VehicleByID.ItemID);
            Custdys.ItemStatusID = ItemsStatusID;
            Custdys.RequestBeneficiaryID = 1;  
            Custdys.AttributeIds = CustdyOld.AttributeIds;
            Custdys.AttributeNames = CustdyOld.AttributeNames;
            Custdys.InternalCode = CustdyOld.InternalCode; 
            Custdys.Quantity = 1;
            Custdys.BarCode = VehicleByID.SerialNumber;
            Custdys.CustdyById = 2;
            Custdys.TransactionID = VehicleByID.ID;
            Custdys.VehiclesTableID = VehicleByID.ID;
            Custdys.ItemsQuantitiesID = 0;
            Custdys.IsVehicles = true;
            Custdys.Active = true;
            Custdys.StartDate = DateTime.Now;
            Custdys.CreationDate = DateTime.Now;
            Custdys.CreatedBy = User.Identity.GetUserName();
            _context.Add(Custdys);


            var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.ItemID == Convert.ToInt32(VehicleByID.ItemID) && a.InternalCode == CustdyOld.InternalCode && a.WarehouseId == VehicleByID.WarehouseID).FirstOrDefault();

            if (TotalQuantitieOld != null)
            {
                TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitieOld.ID;
                TotalQuantitiesLog.OldQuantitie = TotalQuantitieOld.Quantitie;
                TotalQuantitieOld.Quantitie = TotalQuantitieOld.Quantitie - 1;
                TotalQuantitieOld.LastUpdate = DateTime.Now;
                TotalQuantitieOld.LastUserUpdate = User.Identity.GetUserName();
                TotalQuantitiesLog.NewQuantitie = TotalQuantitieOld.Quantitie;
                TotalQuantitiesLog.LastDateUpdate = DateTime.Now;
                _context.Add(TotalQuantitiesLog);
            }

            VehicleByID.NationalID = NationalIDH;
            VehicleByID.WarehouseID = 0;
            
            _context.SaveChanges();

            return Json(new { success = 1 });
        }

        // GET: Stock/Vehicles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicles = await _context.Vehicle.FindAsync(id);
            if (vehicles == null)
            {
                return NotFound();
            }

            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Warehouse.Mechanisms == true && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();


            ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(a => a.Mechanisms == true && WarehouseIDs.Contains(a.WarehouseID)), "WarehouseID", "WarehouseName", vehicles.WarehouseID);

          //  var CarCompanyId = _context.Cars.Where(a => a.ID == vehicles.CarID).Select(a => a.CarCompanyId).FirstOrDefault();
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.ItemsGroup.Mechanisms == true && a.IsActive == true), "ItemID", "Name");
            //ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name", CarCompanyId);
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["VehiclesStatusId"] = new SelectList(_context.VehiclesStatus, "ID", "Name");
            ViewData["VehicleUseTypeId"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            ViewData["YearsTBId"] = new SelectList(_context.YearsTB, "ID", "Name");
            // ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name", vehicles.CarID);
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name",vehicles.CarCategoryId);
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name", vehicles.CarColorId);
            return View(vehicles);
        }

        // POST: Stock/Vehicles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Vehicles vehicles)
        {
            if (id != vehicles.ID)
            {
                return NotFound();
            }
            //if (vehicles.WarehouseID == 0)
            //    ModelState.AddModelError(nameof(vehicles.WarehouseID), "اختر مستودع");
            
            if (ModelState.IsValid)
            {

                try
                {
                    _context.Update(vehicles);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehiclesExists(vehicles.ID))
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
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Warehouse.Mechanisms == true && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();


            ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(a => a.Mechanisms == true && WarehouseIDs.Contains(a.WarehouseID)), "WarehouseID", "WarehouseName", vehicles.WarehouseID);

            //var CarCompanyId = _context.Cars.Where(a => a.ID == vehicles.CarID).Select(a => a.CarCompanyId).FirstOrDefault();
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.ItemsGroup.Mechanisms == true && a.IsActive == true), "ItemID", "Name");
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["VehiclesStatusId"] = new SelectList(_context.VehiclesStatus, "ID", "Name");
            ViewData["VehicleUseTypeId"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            ViewData["YearsTBId"] = new SelectList(_context.YearsTB, "ID", "Name");
            //ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name", vehicles.CarID);
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name", vehicles.CarColorId);
            return View(vehicles);
        }


        private bool VehiclesExists(int id)
        {
            return _context.Vehicle.Any(e => e.ID == id);
        }
    }
}
