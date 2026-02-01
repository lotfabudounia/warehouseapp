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
    public class VehiclesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public VehiclesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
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


        public async Task<IActionResult> StocksVehiclesList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.CarCompany.Name.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Count();
                        var data = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.CarCompany.Name.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Vehicles", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                    case 2:
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.VehicleUseTypes.Name.Contains(searchval)   && ( WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Count();
                        var data5 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.VehicleUseTypes.Name.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Vehicles", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data5);
                    case 3:
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.SerialNumber.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Count();
                        var data2 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.SerialNumber.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Vehicles", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data2);
                    case 4:
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.ChassisNumber.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Count();
                        var data3 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.ChassisNumber.Contains(searchval) && (WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Vehicles", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data3);
                    case 5:
                        total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.PlateNumber==searchval && (WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Count();
                        var data4 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x => x.PlateNumber==searchval && (WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Vehicles", "/Index", "");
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
                total = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x =>  WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null ).Count();
                var data4 = _context.Vehicle.Include(x => x.VehicleUseTypes).Include(x => x.Item).Include(x => x.CategoryCars).Include(x => x.CarCompany).Include(x => x.CarColor).Where(x =>  WarehouseIDs.Contains(x.WarehouseID) && x.NationalID != null).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "Vehicles", "/Index", "");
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
            ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name");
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

        // GET: Stock/Vehicles/Create
        public IActionResult Create()
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Warehouse.Mechanisms == true && (a.WarehouseOfficialTypeID == 4 || a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();


            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.ItemsGroup.Mechanisms == true && a.IsActive == true), "ItemID", "Name");
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(a => a.Mechanisms == true && WarehouseIDs.Contains(a.WarehouseID) && a.IsActive == true), "WarehouseID", "WarehouseName");
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["VehiclesStatusId"] = new SelectList(_context.VehiclesStatus, "ID", "Name");
            ViewData["VehicleUseTypeId"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            ViewData["YearsTBId"] = new SelectList(_context.YearsTB.OrderByDescending(x => x.Name), "ID", "Name");
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            ViewData["CarColorId"] = new SelectList(_context.CarColor, "ID", "Name");
            return View();
        }

        // POST: Stock/Vehicles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Vehicles vehicles)
        {
            vehicles.Available = true;
            vehicles.CreatedBy = User.Identity.GetUserName();
            vehicles.CreationDate = DateTime.Now;
            if (ModelState.IsValid || vehicles.WarehouseID != 0)
            {
                _context.Add(vehicles);
                await _context.SaveChangesAsync();

                var GetDept = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.stpstid).FirstOrDefault();
                //var CarName = _context.Cars.Where(a => a.ID == vehicles.CarID).Select(a => a.Name).FirstOrDefault();
                var CarCatgory = _context.CategoryCar.Where(a => a.ID == vehicles.CarCategoryId).Select(a => a.Name).FirstOrDefault();

                int ItemsStatusID = 0;
                if (vehicles.StatusID == 1)
                {
                    ItemsStatusID = 1;
                }
                else if (vehicles.StatusID == 2)
                {
                    ItemsStatusID = 4;
                }
                else if (vehicles.StatusID == 3)
                {
                    ItemsStatusID = 3;
                }

                var AttributesValueID = vehicles.CarCategoryId.ToString() + "-" + vehicles.YearsID.ToString();
                 
                var YearsTBName = _context.YearsTB.Where(a => a.ID == vehicles.YearsID).Select(a => a.Name).FirstOrDefault();
                var AttributesValueNames = CarCatgory + "-" + YearsTBName;

                if (AttributesValueID != "")
                {
                    Regex nymber = new Regex(@"^\d+");
                    var sp = AttributesValueID.Split('-').OrderBy(x => Convert.ToInt32(nymber.Match(x).Value)).ThenBy(x => nymber.Replace(x, ""));

                    AttributesValueID = "";
                    foreach (var t in sp)
                    {
                        var AttName = _context.AttributesValue.Include(x => x.Attribute).Where(x => x.AttributesValueID == Convert.ToInt32(t)).Select(x => x.AttributeValueName + '/' + x.Attribute.AttributeName).FirstOrDefault();
                        if (AttributesValueID == "")
                        {
                            AttributesValueID = t;
                        }
                        else
                        {
                            AttributesValueID = AttributesValueID + "-" + t;
                        }
                    }
                }

                var InternalCode = vehicles.ItemID.ToString() + AttributesValueID.Replace("-", "");

                ItemQuantities ItemQuantitie = new ItemQuantities();
                ItemQuantitie.TypeID = 4;
                ItemQuantitie.InternalCode = InternalCode;
                ItemQuantitie.ItemId = Convert.ToInt32(vehicles.ItemID);
                ItemQuantitie.WarehouseID = vehicles.WarehouseID;
                ItemQuantitie.NationalID = User.Identity.GetUserName();
                ItemQuantitie.DepartmentID = GetDept;
                ItemQuantitie.AttributeIds = AttributesValueID;
                ItemQuantitie.AttributeNames = AttributesValueNames;
                ItemQuantitie.BarCode = vehicles.SerialNumber;
                ItemQuantitie.ItemStatusID = ItemsStatusID;
                ItemQuantitie.TransactionID = vehicles.ID;
                ItemQuantitie.InsideQuantity = 1;
                ItemQuantitie.OutsideQuantity = 0;
                ItemQuantitie.CreatedBy = User.Identity.GetUserName();
                ItemQuantitie.CreationDate = DateTime.Now;
                _context.ItemsQuantities.Add(ItemQuantitie);
                _context.SaveChanges();

                Custdy Custdys = new Custdy();
                Custdys.InternalCode = InternalCode;
                Custdys.BarCodeInternal = vehicles.SerialNumber;
                Custdys.SerialNumber = vehicles.SerialNumber;
                Custdys.WarehouseID = vehicles.WarehouseID;
                Custdys.FiscalYear = DateTime.Now.Year.ToString();
                Custdys.NationalID = User.Identity.GetUserName();
                Custdys.DepartmentID = GetDept;
                Custdys.ItemID = Convert.ToInt32(vehicles.ItemID);
                Custdys.ItemStatusID = ItemsStatusID;
                Custdys.RequestBeneficiaryID = 0;
                Custdys.AttributeIds = AttributesValueID;
                Custdys.AttributeNames = AttributesValueNames;
                Custdys.Quantity = 1;
                Custdys.BarCode = vehicles.SerialNumber;
                Custdys.CustdyById = 7;
                Custdys.TransactionID = vehicles.ID;
                Custdys.VehiclesTableID = vehicles.ID;
                Custdys.ItemsQuantitiesID = ItemQuantitie.ID;
                Custdys.IsVehicles = true;
                Custdys.Active = true;
                Custdys.StartDate = DateTime.Now;
                Custdys.CreationDate = DateTime.Now;
                Custdys.CreatedBy = User.Identity.GetUserName();
                _context.Add(Custdys);
                _context.SaveChanges();


                var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.ItemID == Convert.ToInt32(vehicles.ItemID) && a.InternalCode == InternalCode && a.WarehouseId == vehicles.WarehouseID).FirstOrDefault();

                if (TotalQuantitieOld != null)
                {
                    TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                    TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitieOld.ID;
                    TotalQuantitiesLog.OldQuantitie = TotalQuantitieOld.Quantitie;
                    TotalQuantitieOld.Quantitie = TotalQuantitieOld.Quantitie + 1;
                    TotalQuantitieOld.LastUpdate = DateTime.Now;
                    TotalQuantitieOld.LastUserUpdate = User.Identity.GetUserName();
                    TotalQuantitiesLog.NewQuantitie = TotalQuantitieOld.Quantitie;
                    TotalQuantitiesLog.LastDateUpdate = DateTime.Now;
                    _context.Add(TotalQuantitiesLog);
                    _context.SaveChanges();
                }
                else
                {
                    TotalQuantities TotalQuantitie = new TotalQuantities();
                    TotalQuantitie.ItemID = Convert.ToInt32(vehicles.ItemID);

                    TotalQuantitie.InternalCode = InternalCode;
                    TotalQuantitie.WarehouseId = vehicles.WarehouseID;
                    TotalQuantitie.BarCode = vehicles.SerialNumber;
                    TotalQuantitie.Quantitie = 1;
                    TotalQuantitie.ItemStatusID = ItemsStatusID;
                    TotalQuantitie.AttributeIds = AttributesValueID;
                    TotalQuantitie.AttributeNames = AttributesValueNames;
                    TotalQuantitie.LastUpdate = DateTime.Now;
                    TotalQuantitie.LastUserUpdate = User.Identity.GetUserName();
                    _context.Add(TotalQuantitie);
                    _context.SaveChanges();

                    TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                    TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitie.ID;
                    TotalQuantitiesLog.OldQuantitie = 0;
                    TotalQuantitiesLog.NewQuantitie = 1;
                    TotalQuantitiesLog.LastDateUpdate = DateTime.Now;

                    _context.Add(TotalQuantitiesLog);
                    _context.SaveChanges();
                }

                return RedirectToAction(nameof(Index));
            }
            return View(vehicles);
        }


        public JsonResult CheckVehicles(string SerialNumber, string ChassisNumber, string PlateNumber, string Letter1, string Letter2, string Letter3, string LetterE1, string LetterE2, string LetterE3)
        { 
            var HaveChassisNumber = _context.Vehicle.Where(a => a.ChassisNumber == ChassisNumber).Count();
            var HaveSerialNumber = _context.Vehicle.Where(a => a.SerialNumber == SerialNumber).Count();
            var HavePlateNumber = _context.Vehicle.Where(a => a.PlateNumber == PlateNumber && a.Letter1 == Letter1 && a.Letter2 == Letter2 && a.Letter3 == Letter3 && a.LetterE1 == LetterE1 && a.LetterE2 == LetterE2 && a.LetterE3 == LetterE3).Count();

            var success = 1;

            if (HaveChassisNumber > 0)
            {
                success = 2;
            }
            if (HaveSerialNumber > 0)
            {
                success = 3;
            }
            if (HavePlateNumber > 0)
            {
                success = 4;
            } 
            return Json(new { success });
        }
        public JsonResult CheckoldVehicles(string id,string SerialNumber, string ChassisNumber, string PlateNumber, string Letter1, string Letter2, string Letter3, string LetterE1, string LetterE2, string LetterE3)
        {
            int VId = int.Parse(id);
            var HaveChassisNumber = _context.Vehicle.Where(a => a.ChassisNumber == ChassisNumber && a.ID!= VId).Count();
            var HaveSerialNumber = _context.Vehicle.Where(a => a.SerialNumber == SerialNumber && a.ID != VId).Count();
            var HavePlateNumber = _context.Vehicle.Where(a => a.ID != VId&&a.PlateNumber == PlateNumber && a.Letter1 == Letter1 && a.Letter2 == Letter2 && a.Letter3 == Letter3 && a.LetterE1 == LetterE1 && a.LetterE2 == LetterE2 && a.LetterE3 == LetterE3).Count();

            var success = 1;

            if (HaveChassisNumber > 0)
            {
                success = 2;
            }
            if (HaveSerialNumber > 0)
            {
                success = 3;
            }
            if (HavePlateNumber > 0)
            {
                success = 4;
            } 
            return Json(new { success });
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
           // VehicleByID.WarehouseID = 0;
            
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

           // var CarCompanyId = _context.Cars.Where(a => a.ID == vehicles.CarID).Select(a => a.CarCompanyId).FirstOrDefault();
            ViewData["ItemId"] = new SelectList(_context.Item.Where(a => a.ItemsGroup.Mechanisms == true && a.IsActive == true), "ItemID", "Name");
            //ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name", CarCompanyId);
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["VehiclesStatusId"] = new SelectList(_context.VehiclesStatus, "ID", "Name");
            ViewData["VehicleUseTypeId"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            ViewData["YearsTBId"] = new SelectList(_context.YearsTB, "ID", "Name");
            //ViewData["CarID"] = new SelectList(_context.Cars, "ID", "Name", vehicles.CarID);
            ViewData["CarCategoryId"] = new SelectList(_context.CategoryCar, "ID", "Name");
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
            return View(vehicles);
        }

        // GET: Stock/Vehicles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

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

        // POST: Stock/Vehicles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehicles = await _context.Vehicle.FindAsync(id);
            _context.Vehicle.Remove(vehicles);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VehiclesExists(int id)
        {
            return _context.Vehicle.Any(e => e.ID == id);
        }
    }
}
