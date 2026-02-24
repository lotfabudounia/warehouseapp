using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Main.Services.Common;
using Main.Services.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PgdPlatformSystems.Models;
using PgdPlatformSystems.Services;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class VehicleRequestMastersWarehosesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;
        private readonly IOptions<AppSettings> appSettings;

        public VehicleRequestMastersWarehosesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService, IOptions<AppSettings> app)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _stockService = stockService;
            appSettings = app;
        }
        public IActionResult MyRequests()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        public IActionResult NewRequest()
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Warehouse.Mechanisms == true && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();
            
            //ViewData["ToWarehouseID"] = new SelectList(_context.Warehouse.Where(a => WarehouseIDs.Contains(a.WarehouseID)), "WarehouseID", "WarehouseName");
            ViewData["ToWarehouseID"] = new SelectList(_context.Warehouse.Where(a => WarehouseIDs.Contains(a.WarehouseID) && a.WarehouseNatureID == 2 && a.Mechanisms == true), "WarehouseID", "WarehouseName");

            ViewData["VehicleUseTypesID"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            ViewData["CategoryCarsId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
           // ViewData["CarId"] = new SelectList(_context.Cars, "ID", "Name");
            ViewData["ItemId"] = new SelectList(_context.Item.Where(e => e.GroupId == 87), "ItemID", "Name");

            return View();
        }
        public IActionResult ManagerApproval()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

       // [ClaimRequirement(ClaimTypes.Role, "VehicleRequestWarehoses.MainManagerApproval")]
        public IActionResult MainManagerApproval()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

     //   [ClaimRequirement(ClaimTypes.Role, "VehicleRequestWarehoses.ReceiptRequestWarehoses")]
        public IActionResult ReceiptRequestWarehoses()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

      //  [ClaimRequirement(ClaimTypes.Role, "VehicleRequestWarehoses.ReceiptRequestWarehoses")]
        public IActionResult AllReceiptRequestsWarehoses()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> ReceiptRequestWarehosesAction(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var VehicleRequestMasterByID = await _context.VehicleRequestMaster.FindAsync(id);
            if (VehicleRequestMasterByID == null)
            {
                return NotFound();
            }

            return View(VehicleRequestMasterByID);
        }

        public async Task<IActionResult> ReceiptRequestWarehosesActionSelected(long id)
        {
            long[] VehicleRequestDetailsIDs = _context.VehicleRequestDetails.Where(a => a.VehicleRequestMasterId == id && (a.VehicleRequestDetailsStatusID == 2 || a.VehicleRequestDetailsStatusID == 3)).Select(a => a.Id).ToArray();

            var data = await _context.Custdys.Include(t => t.Vehicle).Include(t=>t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => VehicleRequestDetailsIDs.Contains(x.VehicleRequestDetailsID) && x.Active == true && x.BookVehicles == true).ToListAsync();

            return View(data);
        }

        public async Task<IActionResult> ReceiptRequestWarehosesActionSelectedDone(long id)
        {
            var data = await _context.Custdys.Include(t => t.Vehicle).Include(t=>t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.VehicleRequestDetailsID == id && x.BookVehicles == true).ToListAsync();

            return View(data);
        }


        public async Task<IActionResult> AllReceiptRequestsWarehosesList(int Pages, int Takes, int searchText, string searchval)
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Warehouse.Mechanisms == true && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else

                    skip = ((Pages - 1) * Takes);

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 6 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 6 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    item.FromWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.FromWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 6 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 6 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    item.FromWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.FromWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                }

                return View(data);
            }
        }

        public async Task<IActionResult> ReceiptRequestWarehosesList(int Pages, int Takes, int searchText, string searchval)
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Warehouse.Mechanisms == true && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else

                    skip = ((Pages - 1) * Takes);

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 5 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 5 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    item.FromWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.FromWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault(); 
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 9 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 9 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    item.FromWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.FromWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                }

                return View(data);
            }
        }


        public JsonResult ReceiptVehicleDone(long id, string activateCode)
        {
            var Success = 0;
            
            var VehicleRequestMasterActivateCode = _context.VehicleRequestMaster.Where(x => x.Id == id && x.ActivateCode == activateCode).Count();


            if (VehicleRequestMasterActivateCode == 0)
            {
                return Json(new { success = 2 });
            }
            else
            {
                var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(x => x.Id == id && x.ActivateCode == activateCode).FirstOrDefault();
                var VehicleRequestDetailsApproved = _context.VehicleRequestDetails.Where(x => x.VehicleRequestMasterId == id && (x.VehicleRequestDetailsStatusID == 2 || x.VehicleRequestDetailsStatusID == 3)).ToList();

                var HR_EmployeesByID = _context.HR_Employees.Where(a => a.nationalid == VehicleRequestMasterByID.NationalID).FirstOrDefault();

                foreach (var item in VehicleRequestDetailsApproved)
                {
                    var CustdysBuDetailsID = _context.Custdys.Include(t => t.Item).Include(t => t.Vehicle).Include(t=>t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.VehicleRequestDetailsID == item.Id && x.Active == true && x.BookVehicles == true).FirstOrDefault();


                    ItemQuantities ItemQuantitie = new ItemQuantities();
                    ItemQuantitie.TypeID = 2;
                    ItemQuantitie.ItemId = Convert.ToInt32(CustdysBuDetailsID.ItemID);
                    ItemQuantitie.AttributeIds = CustdysBuDetailsID.AttributeIds;
                    ItemQuantitie.AttributeNames = CustdysBuDetailsID.AttributeNames;
                    ItemQuantitie.WarehouseID = VehicleRequestMasterByID.FromWarehouseID;
                    ItemQuantitie.NationalID = VehicleRequestMasterByID.NationalID;
                    ItemQuantitie.DepartmentID = HR_EmployeesByID.stpstid;
                    ItemQuantitie.MensurationMovementID = CustdysBuDetailsID.Item.MensurationMovementID;
                    ItemQuantitie.MensurationRequestsID = CustdysBuDetailsID.Item.MensurationRequestsID;
                    ItemQuantitie.BarCode = CustdysBuDetailsID.BarCode;
                    ItemQuantitie.InternalCode = CustdysBuDetailsID.InternalCode;
                    ItemQuantitie.ItemStatusID = 1;
                    ItemQuantitie.TransactionID = Convert.ToInt32(VehicleRequestMasterByID.Id);
                    ItemQuantitie.InsideQuantity = 0;
                    ItemQuantitie.OutsideQuantity = item.QuantityApproved;
                    ItemQuantitie.CreatedBy = User.Identity.GetUserName();
                    ItemQuantitie.CreationDate = DateTime.Now;
                    _context.ItemsQuantities.Add(ItemQuantitie);
                    _context.SaveChanges();

                    var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.ItemID == Convert.ToInt32(CustdysBuDetailsID.ItemID) && a.InternalCode == CustdysBuDetailsID.InternalCode && a.WarehouseId == VehicleRequestMasterByID.FromWarehouseID).FirstOrDefault();

                    if (TotalQuantitieOld != null)
                    {
                        TotalQuantitiesLogs TotalQuantitiesLog = new TotalQuantitiesLogs();
                        TotalQuantitiesLog.TotalQuantitiesId = TotalQuantitieOld.ID;
                        TotalQuantitiesLog.OldQuantitie = TotalQuantitieOld.Quantitie;
                        TotalQuantitieOld.Quantitie = TotalQuantitieOld.Quantitie - item.QuantityApproved;
                        TotalQuantitieOld.LastUpdate = DateTime.Now;
                        TotalQuantitieOld.LastUserUpdate = User.Identity.GetUserName();
                        TotalQuantitiesLog.NewQuantitie = TotalQuantitieOld.Quantitie;
                        TotalQuantitiesLog.LastDateUpdate = DateTime.Now;
                        _context.Add(TotalQuantitiesLog);
                        _context.SaveChanges();
                    }

                    var CustdysDone = _context.Custdys.Include(t => t.Vehicle).Include(t => t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.VehicleRequestDetailsID == item.Id && x.Active == true && x.BookVehicles == true).ToList();

                    foreach (var item2 in CustdysDone)
                    {
                        var CustdyOld = _context.Custdys.Where(a => a.ID == item2.ID).FirstOrDefault();
                        CustdyOld.Active = false;
                        CustdyOld.EndDate = DateTime.Now;
                        CustdyOld.ModifiedDate = DateTime.Now;
                        CustdyOld.ModifiedBy = User.Identity.GetUserName();

                        Custdy Custdys = new Custdy();
                        Custdys.Price = CustdyOld.Price;
                        Custdys.TaxValue = CustdyOld.TaxValue;
                        Custdys.SupplyDepartmentId = CustdyOld.SupplyDepartmentId;
                        Custdys.MovementSupplyTypeID = CustdyOld.MovementSupplyTypeID; 
                        Custdys.BarCodeInternal = CustdyOld.BarCodeInternal;
                        Custdys.InternalCode = CustdyOld.InternalCode;
                        Custdys.SerialNumber = CustdyOld.SerialNumber;
                        Custdys.FiscalYear = DateTime.Now.Year.ToString();
                        Custdys.NationalID = VehicleRequestMasterByID.NationalID;
                        Custdys.DepartmentID = HR_EmployeesByID.stpstid;
                        Custdys.ItemID = Convert.ToInt32(item2.ItemID);
                        Custdys.ItemStatusID = CustdyOld.ItemStatusID;
                        Custdys.AttributeIds = item2.AttributeIds;
                        Custdys.AttributeNames = item2.AttributeNames;
                        Custdys.VehiclesTableID = item2.VehiclesTableID;
                        Custdys.RequestBeneficiaryID = 1;
                        Custdys.Quantity = 1;
                        Custdys.BarCode = item2.BarCode;
                        Custdys.Description = item2.Description;
                        Custdys.CustdyById = 2;
                        Custdys.TransactionID = VehicleRequestMasterByID.Id;
                        Custdys.ItemsQuantitiesID = ItemQuantitie.ID;
                        Custdys.Active = true;
                        Custdys.IsVehicles = true;
                        Custdys.StartDate = DateTime.Now;
                        Custdys.CreationDate = DateTime.Now;
                        Custdys.CreatedBy = User.Identity.GetUserName();
                        _context.Add(Custdys);
                        _context.SaveChanges();
                    }
                }

                VehicleRequestMasterByID.VehicleRequestWarehousesMasterStatusID = 6;
                VehicleRequestMasterByID.DateForm7 = DateTime.Today;
                var RequestMasterCountForm7 = _context.VehicleRequestMaster.Where(a => a.CreationDate.Year == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.RequestMasters.Where(a => a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.Movment.Where(a => a.MovementSupplyTypeId == 2 && a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count();
                RequestMasterCountForm7 = RequestMasterCountForm7 + 1;
                VehicleRequestMasterByID.NoForm7 = RequestMasterCountForm7.ToString();
                  

                VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
                VehicleRequestMasterLog.VehicleRequestMasterId = VehicleRequestMasterByID.Id;
                VehicleRequestMasterLog.VehicleRequestMasterStatusId = 6;
                VehicleRequestMasterLog.CreationDate = DateTime.Now;
                VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
                _context.Add(VehicleRequestMasterLog);

                _context.SaveChangesAsync();
                Success = 1;
                return Json(new { success = Success });
            }
        }

        public async Task<IActionResult> MainManagerApprovalAction(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id && a.VehicleRequestWarehousesMasterStatusID == 9).FirstOrDefault();
            if (VehicleRequestMasterByID == null)
            {
                return NotFound();
            }

            if (VehicleRequestMasterByID.FromWarehouseID == 0)
            {
                int HR_MJR_ST_ID = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
                ViewData["FromWarehouseID"] = new SelectList(_context.Warehouse.Where(a => a.Mechanisms == true && a.HR_MJR_ST_ID == HR_MJR_ST_ID), "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["FromWarehouseID"] = new SelectList(_context.Warehouse.Where(a => a.WarehouseID == VehicleRequestMasterByID.FromWarehouseID), "WarehouseID", "WarehouseName");
            }

            return View(VehicleRequestMasterByID);
        }

        public async Task<IActionResult> MainManagerApprovalActionList(int id)
        {
            var data = await _context.VehicleRequestDetails.Include(t => t.Items).Include(t => t.CarsCompany).Include(t => t.CategoryCars).Include(t => t.VehicleRequestMaster).Include(t => t.RequestStatusDetails).Where(x => x.VehicleRequestMasterId == id).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> MainManagerApprovalActionCustdyList(int Carid, long WarehouseID, long DetailsID,int TypeID)
        {
            var data = await _context.Custdys.Include(t => t.Vehicle).Include(t => t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.Vehicle.ItemID == Carid && x.WarehouseID == WarehouseID && x.Active == true && x.BookVehicles == false && x.Vehicle.TypeOfUseID == TypeID).ToListAsync();


            var VehicleRequestDetailsCount = _context.VehicleRequestDetails.Where(x => x.Id == DetailsID && (x.VehicleRequestDetailsStatusID == 2 || x.VehicleRequestDetailsStatusID == 3)).Count();

            foreach (var item in data)
            {
                if (VehicleRequestDetailsCount > 0)
                {
                    item.WarehouseSelected = true;
                }
                else
                {
                    item.WarehouseSelected = false;
                }
            }
            return View(data);
        }

        public async Task<IActionResult> MyRequestsMasterList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID != 0 && x.NationalID == User.Identity.GetUserName()).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID != 0 && x.NationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                }
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.NationalID == User.Identity.GetUserName() && x.VehicleRequestWarehousesMasterStatusID != 0).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.NationalID == User.Identity.GetUserName() && x.VehicleRequestWarehousesMasterStatusID != 0).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                }
                return View(data);

            }
        }


        public async Task<IActionResult> ManagerApprovalList(int Pages, int Takes, int searchText, string searchval)
        { 
                Paging pg = new Paging(_httpContextAccessor);
                int skip = 0;
                int total = 0;
                if (searchText == 1)
                {
                    if (Pages == 1)
                        skip = 0;
                    else

                        skip = ((Pages - 1) * Takes);
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                        item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    }
                    return View(data);
                }
                else
                {
                    if (Pages == 1)
                        skip = 0;
                    else
                        skip = ((Pages - 1) * Takes);
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                        item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    }
                    return View(data);
                }
            return View();
        }


        public async Task<IActionResult> MainManagerApprovalList(int Pages, int Takes, int searchText, string searchval)
        {
            var hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName() && a.ismanager == true).Select(a => a.hrmjrstid).FirstOrDefault();

            if (hrmjrstid == 25)
            {
                Paging pg = new Paging(_httpContextAccessor);
                int skip = 0;
                int total = 0;
                if (searchText == 1)
                {
                    if (Pages == 1)
                        skip = 0;
                    else

                        skip = ((Pages - 1) * Takes);
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 9).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 9).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                        item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    }
                    return View(data);
                }
                else
                {
                    if (Pages == 1)
                        skip = 0;
                    else
                        skip = ((Pages - 1) * Takes);
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 9).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 9).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                        item.ToWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == item.ToWarehouseID).Select(i => i.WarehouseName).FirstOrDefault();
                    }
                    return View(data);
                }
            }
            return View();
        }

        public static int GenerateRandomInt(int min, int max)
        {
            int _min = min;//1000;
            int _max = max;// 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }


        public async Task<bool> SendMessage(string MassegeBody, string PhoneNumbers)
        {
            //const string baseUrl = "http://app2:219/api/SmsMessage";
            //using (var client = new HttpClient())
            //{
            //    SMSParameters sMSParameters = new SMSParameters();
            //    sMSParameters.MessageBody = MassegeBody;
            //    sMSParameters.PhoneNumbers = new string[0];
            //    sMSParameters.PhoneNumber = appSettings.Value.MessageIsTest == "1" ? appSettings.Value.MobileTest : PhoneNumbers;
            //    //sMSParameters.PhoneNumber = PhoneNumbers;
            //    string body = JsonSerializer.Serialize(sMSParameters);
            //    client.DefaultRequestHeaders.Accept
            //            .Add(new MediaTypeWithQualityHeaderValue("application/json"));  //ACCEPT header
            //    HttpContent Content = new StringContent(body,
            //                                        Encoding.UTF8,
            //                                        "application/json");//CONTENT-TYPE header
            //    using (var response = await client.PostAsync(baseUrl, Content))
            //    {
            //        return true;
            //    }
            //}
            //return false;
            RICHSMS Sendsms = new RICHSMS();
            string[] Numbers = { PhoneNumbers };
            await Sendsms.SendSMSToList("FSF-it", Numbers, MassegeBody);
            return true;
        }

        public async Task<IActionResult> ConfirmVehicalWarehousesRequest(int id, int StatusID)
        {
            var Success = 1;
            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();

            var VehicleRequestDetailsCount = _context.VehicleRequestDetails.Where(x => x.VehicleRequestMasterId == id && (x.VehicleRequestDetailsStatusID == 2 || x.VehicleRequestDetailsStatusID == 3)).Count();

            var VehicleRequestDetails = _context.VehicleRequestDetails.Where(x => x.VehicleRequestMasterId == id && (x.VehicleRequestDetailsStatusID == 2 || x.VehicleRequestDetailsStatusID == 3)).ToList();

            int FlagCount = 0;
            if(StatusID == 9)
            {
                foreach (var item in VehicleRequestDetails)
                {
                    var CustdysByDeitailsID = _context.Custdys.Where(a => a.VehicleRequestDetailsID == item.Id && a.BookVehicles == true).Count();

                    if (CustdysByDeitailsID != item.QuantityApproved)
                    {
                        FlagCount = 1;
                    }
                }

                if (VehicleRequestDetailsCount < 1 || FlagCount > 0)
                {
                    Success = 2;
                }
                else
                {
                    VehicleRequestMasterByID.VehicleRequestWarehousesMasterStatusID = StatusID;
                    VehicleRequestMasterByID.ReasonRefuse = "";
                    string activateCode = GenerateRandomInt(1000, 9999).ToString();
                    VehicleRequestMasterByID.ActivateCode = activateCode; 
                     
                    await _context.SaveChangesAsync();

                    VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
                    VehicleRequestMasterLog.VehicleRequestMasterId = id;
                    VehicleRequestMasterLog.VehicleRequestMasterStatusId = StatusID;
                    VehicleRequestMasterLog.CreationDate = DateTime.Now;
                    VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
                    _context.Add(VehicleRequestMasterLog);

                    await _context.SaveChangesAsync();


                    VehicleRequestMasterByID.FromWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == VehicleRequestMasterByID.FromWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();

                    var HR_EMP = _context.HR_Employees.Where(x => x.nationalid == VehicleRequestMasterByID.NationalID).FirstOrDefault();
                    SendMessage(" تم تحديد كمية المركبات التي تم طلبها من قبلكم وبإمكانك الآن التوجه ل" + VehicleRequestMasterByID.FromWarehouseName + " لإستلامها عن طريق تسليم كود التحقق " + VehicleRequestMasterByID.ActivateCode + " لأمين المستودع ", HR_EMP.mobail);

                }
            }
            else
            {
                VehicleRequestMasterByID.VehicleRequestWarehousesMasterStatusID = StatusID;
                VehicleRequestMasterByID.ReasonRefuse = "";


                await _context.SaveChangesAsync();
                VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
                VehicleRequestMasterLog.VehicleRequestMasterId = id;
                VehicleRequestMasterLog.VehicleRequestMasterStatusId = StatusID;
                VehicleRequestMasterLog.CreationDate = DateTime.Now;
                VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
                _context.Add(VehicleRequestMasterLog);

                await _context.SaveChangesAsync();
                
            }
            return Json(new { success = Success });
        }


        public async Task<IActionResult> RejectVehicalWarehouseRequest(int id, string Reason, int StatusID)
        {
            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();

            VehicleRequestMasterByID.VehicleRequestWarehousesMasterStatusID = StatusID;
            VehicleRequestMasterByID.FromWarehouseID = 0;
            VehicleRequestMasterByID.ReasonRefuse = Reason;

            await _context.SaveChangesAsync();
            VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
            VehicleRequestMasterLog.VehicleRequestMasterId = id;
            VehicleRequestMasterLog.VehicleRequestMasterStatusId = StatusID;
            VehicleRequestMasterLog.Note = Reason;
            VehicleRequestMasterLog.CreationDate = DateTime.Now;
            VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
            _context.Add(VehicleRequestMasterLog);

            await _context.SaveChangesAsync();

            if(StatusID == 4)
            {
                var vehicleRequestDetails = _context.VehicleRequestDetails.Where(a => a.VehicleRequestMasterId == id && a.VehicleRequestDetailsStatusID != 4).ToList();

                foreach (var item in vehicleRequestDetails)
                {
                    item.VehicleRequestDetailsStatusID = 4;
                    item.QuantityApproved = 0;
                    var CustdyByCarID = _context.Custdys.Where(a => a.VehicleRequestDetailsID == item.Id).ToList();
                    foreach (var item2 in CustdyByCarID)
                    {
                        item2.BookVehicles = false;
                        item2.VehicleRequestDetailsID = 0;
                        await _context.SaveChangesAsync();
                    }

                }
            }
            
            return Json(new { success = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewRequest(VehicleRequestMaster VehicleRequestMasters)
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Warehouse.Mechanisms == true && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();

            VehicleRequestMasters.VehicleUseTypesID = 1;
            VehicleRequestMasters.NationalID = User.Identity.GetUserName();
            var Data = _context.HR_Employees.Where(a => a.nationalid == VehicleRequestMasters.NationalID).FirstOrDefault();
            var MJR_NAME = _context.HR_MJR_STS.Where(a => a.HR_MJR_ST_ID == Data.hrmjrstid).Select(a => a.Sec_unt_Nm).FirstOrDefault();
            VehicleRequestMasters.MJR_ST_ID = Data.hrmjrstid;
            VehicleRequestMasters.MJR_ST_NAME = MJR_NAME;
            VehicleRequestMasters.STP_ST_ID = Data.stpstid;
            VehicleRequestMasters.STP_ST_Name = Data.stpstname;
            VehicleRequestMasters.STP_ST_ID_LVL1 = Data.stpstidlvl1;
            VehicleRequestMasters.STP_ST_Name_LVL1 = Data.stpstnamelvl1;
            VehicleRequestMasters.LevelID = Data.hrgrdid;
            VehicleRequestMasters.LevelName = Data.hrgrdname;
            VehicleRequestMasters.FullName = Data.name; 
            VehicleRequestMasters.CreationDate = DateTime.Now;
            VehicleRequestMasters.CreatedBy = User.Identity.GetUserName();
            VehicleRequestMasters.VehicleRequestWarehousesMasterStatusID = 1;
            VehicleRequestMasters.ToWarehouseID = WarehouseIDs[0];
            _context.Add(VehicleRequestMasters);

            await _context.SaveChangesAsync();

            VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
            VehicleRequestMasterLog.VehicleRequestMasterId = VehicleRequestMasters.Id;
            VehicleRequestMasterLog.VehicleRequestMasterStatusId = 1;
            VehicleRequestMasterLog.CreationDate = DateTime.Now;
            VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
            _context.Add(VehicleRequestMasterLog);

            await _context.SaveChangesAsync();

            var nvc = HttpContext.Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString());
            foreach (var item

                in nvc)
            {
                int count = item.Key.Length;
                if (count > 8)
                {
                    string Key = item.Key.Substring(0, 8);
                    if (Key == "tblValue")
                    {

                        VehicleRequestDetails vehicleRequestDetails = new VehicleRequestDetails();

                        var lines = item.Value.Split(',');
                        long Qty = Convert.ToInt64(lines[3]);
                        int ItemId = Convert.ToInt32(lines[4]);
                        int CategoryCarsId = Convert.ToInt32(lines[5]);
                        int CarCompanyID = Convert.ToInt32(lines[6]);
                        int TypeOfUseID = Convert.ToInt32(lines[7]);

                        //var CarCompanyId = _context.Cars.Where(a => a.ID == CarId).Select(a => a.CarCompanyId).FirstOrDefault();

                        vehicleRequestDetails.Quantity = Qty;
                        vehicleRequestDetails.ItemId = ItemId;
                        vehicleRequestDetails.CategoryCarsId = CategoryCarsId;
                        vehicleRequestDetails.CarCompanyId = CarCompanyID;
                        vehicleRequestDetails.VehicleRequestMasterId = VehicleRequestMasters.Id;
                        vehicleRequestDetails.VehicleRequestDetailsStatusID = 1;
                        vehicleRequestDetails.CreatedBy = User.Identity.GetUserName();
                        vehicleRequestDetails.CreationDate = DateTime.Now;
                        vehicleRequestDetails.TypeOfUseID = TypeOfUseID;

                        _context.VehicleRequestDetails.Add(vehicleRequestDetails);

                        _context.SaveChanges();

                        VehicleRequestDetailsLogs VehicleRequestDetailsLog = new VehicleRequestDetailsLogs();
                        //RequestDetailsLogs.RequestMasterID = RequestMasters.Id;
                        VehicleRequestDetailsLog.VehicleRequestDetailsId = vehicleRequestDetails.Id;
                        VehicleRequestDetailsLog.OldQuantity = 0;
                        VehicleRequestDetailsLog.NewQuantity = Qty;
                        VehicleRequestDetailsLog.VehicleRequestStatusId = 1;
                        VehicleRequestDetailsLog.CreationDate = DateTime.Now;
                        VehicleRequestDetailsLog.CreatedBy = User.Identity.GetUserName();
                        _context.Add(VehicleRequestDetailsLog);

                        _context.SaveChanges();

                    }
                }
            }

            ViewData["CategoryCarsId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            //ViewData["CarId"] = new SelectList(_context.Cars, "ID", "Name");
            ViewData["ItemId"] = new SelectList(_context.Item.Where(e => e.GroupId == 87), "ItemID", "Name");


            return RedirectToAction(nameof(MyRequests));
        }

        public JsonResult CheckNotComplete(int WarehouseID) 
        {
            var total = _context.Vehicle.
        Where(x => x.WarehouseID == WarehouseID && (
       // string.IsNullOrEmpty(x.NationalID) ||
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
        ) //&& (x.isconfirm!=true)
        ).Count();
            if (total > 0)
            {
                TempData["ErrorMessage"] = "يوجد لدي المستودع بيانات مركبات ناقصة برجاء اكمل البيانات اولا";
                return Json(new { success = 0 });
            }

            return Json(new { success = 1 });
        }

        public JsonResult GetRegionMngWarehouse(long WarehouseID)
        {
            int Stp_ST_ID = _context.Warehouse.Where(a => a.WarehouseID == WarehouseID).Select(a => a.Stp_ST_ID).FirstOrDefault();
            int? MAnagerSTP_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == Stp_ST_ID).Select(a => a.managerId).FirstOrDefault();
            var Data = _context.HR_Employees.Where(a => a.hrempid == MAnagerSTP_ST_ID).FirstOrDefault();
            //var Data = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(NationalIdMNG, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();
            if (Data is not null)
            {
                Data.ManagerName = Data.hrgrdname + " / " + Data.name;
                Data.ManagerID = Data.nationalid;
                Data.ManagerFlage = 1;
            }

            return Json(Data);
        }
        public IActionResult AdministrativeApproval()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult WarehouseLogisticsManager()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        public IActionResult OwnerAuthority()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        public IActionResult WarehouseManger()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        public async Task<IActionResult> ConfirmVehicalOfficialRequest(int id, int StatusID)
        {
            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();
            VehicleRequestMasterByID.VehicleRequestWarehousesMasterStatusID = StatusID;
            VehicleRequestMasterByID.ReasonRefuse = "";

            if (StatusID == 11)
            {
                string activateCode = GenerateRandomInt(1000, 9999).ToString();
                VehicleRequestMasterByID.ActivateCode = activateCode;
            }

            await _context.SaveChangesAsync();
            VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
            VehicleRequestMasterLog.VehicleRequestMasterId = id;
            VehicleRequestMasterLog.VehicleRequestMasterStatusId = StatusID;
            VehicleRequestMasterLog.CreationDate = DateTime.Now;
            VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
            _context.Add(VehicleRequestMasterLog);

            await _context.SaveChangesAsync();

            if (VehicleRequestMasterByID.NationalID == "1111111111" || StatusID == 11)
            {
                VehicleRequestMasterByID.FromWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == VehicleRequestMasterByID.FromWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();

                var HR_EMP = _context.HR_Employees.Where(x => x.nationalid == VehicleRequestMasterByID.NationalID).FirstOrDefault();
                SendMessage(" تم تحديد كمية المركبات التي تم طلبها من قبلكم وبإمكانك الآن التوجه ل" + VehicleRequestMasterByID.FromWarehouseName + " لإستلامها عن طريق تسليم كود التحقق " + VehicleRequestMasterByID.ActivateCode + " لأمين المستودع ", HR_EMP.mobail);

            }

            return Json(new { success = 1 });
        }
        public async Task<IActionResult> RejectVehicalOfficialRequest(int id, string Reason, int StatusID)
        {
            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();

            VehicleRequestMasterByID.VehicleRequestWarehousesMasterStatusID = StatusID;
            VehicleRequestMasterByID.ReasonRefuse = Reason;

            await _context.SaveChangesAsync();
            VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
            VehicleRequestMasterLog.VehicleRequestMasterId = id;
            VehicleRequestMasterLog.VehicleRequestMasterStatusId = StatusID;
            VehicleRequestMasterLog.Note = Reason;
            VehicleRequestMasterLog.CreationDate = DateTime.Now;
            VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
            _context.Add(VehicleRequestMasterLog);

            await _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }
        public async Task<IActionResult> AdministrativeApprovalList(int Pages, int Takes, int searchText, string searchval)
        {
            var hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            var STP_ST_LVL1 = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.stpstidlvl1).FirstOrDefault();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else

                    skip = ((Pages - 1) * Takes);

                if (hrmjrstid == 25)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                if (hrmjrstid == 25)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
        }
        public async Task<IActionResult> WarehouseMangerList(int Pages, int Takes, int searchText, string searchval)
        {
            var hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            var STP_ST_LVL1 = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.stpstidlvl1).FirstOrDefault();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else

                    skip = ((Pages - 1) * Takes);

                if (hrmjrstid == 25)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 10 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 10 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 10 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 10 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                if (hrmjrstid == 25)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 10 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 10 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 10 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 10 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
        }
        public async Task<IActionResult> OwnerAuthorityList(int Pages, int Takes, int searchText, string searchval)
        {
            var hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            var STP_ST_LVL1 = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.stpstidlvl1).FirstOrDefault();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else

                    skip = ((Pages - 1) * Takes);

                if (hrmjrstid == 25)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 7 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 7 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 7 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 7 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                if (hrmjrstid == 25)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 7 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 7 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 7 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 7 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
        }

        public async Task<IActionResult> WarehouseLogisticsManagerList(int Pages, int Takes, int searchText, string searchval)
        {
            var hrmjrstid = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            var STP_ST_LVL1 = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.stpstidlvl1).FirstOrDefault();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else

                    skip = ((Pages - 1) * Takes);

                if (hrmjrstid == 25)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 5 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 5 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestWarehousesMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                if (hrmjrstid == 25)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 5 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 5 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestWarehousesMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestWarehousesMasterStatus.Where(a => a.Id == item.VehicleRequestWarehousesMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
        }
       
    }
}
