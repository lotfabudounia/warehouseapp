using IronXL;
using Main.Services.Common;
using Main.Services.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PgdPlatformSystems.Areas.Stock.Models;
using PgdPlatformSystems.Models;
using PgdPlatformSystems.Services;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class VehicleRequestMastersCivilianController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;
        private readonly IOptions<AppSettings> appSettings;

        public VehicleRequestMastersCivilianController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService, IOptions<AppSettings> app)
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

        public IActionResult ManagerApproval()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

       // [ClaimRequirement(ClaimTypes.Role, "VehicleRequestMastersCivil.AdministrativeApproval")]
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
        //  [ClaimRequirement(ClaimTypes.Role, "VehicleRequestMastersCivil.DecisionCommitteeCivil")]
        public IActionResult DecisionCommitteeCivil()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

       // [ClaimRequirement(ClaimTypes.Role, "VehicleRequestMastersCivil.QuarterMasterCivilian")]
        public IActionResult QuarterMasterCivilian()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

       // [ClaimRequirement(ClaimTypes.Role, "VehicleRequestMastersCivil.ReceiptVehicleCivilian")]

        public IActionResult ReceiptVehicleCivilian()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

      //  [ClaimRequirement(ClaimTypes.Role, "VehicleRequestMastersCivil.ReceiptVehicleCivilian")]
        public IActionResult AllReceiptRequestsCivilian()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }



        public async Task<IActionResult> FormNumber7(int Id)
        {
            try
            {
                var data = _context.VehicleRequestMaster.Where(a => a.Id == Id).FirstOrDefault();
                ViewBag.warehouse = _context.Warehouse.Where(a => a.WarehouseID == data.FromWarehouseID).FirstOrDefault();

                long[] DetailsIDs = _context.VehicleRequestDetails.Where(a => a.VehicleRequestMasterId == Id).Select(a => a.Id).ToArray();


                ViewBag.RequestDetails = _context.Custdys.Include(t => t.Item).Include(t => t.Item.Mensuration).Include(t => t.Item.ItemsType).Where(x => DetailsIDs.Contains(x.VehicleRequestDetailsID)).ToList();


                var data4 = _context.VehicleRequestMasterLogs.Where(a => a.VehicleRequestMasterId == Id && a.VehicleRequestMasterStatusId == 7).FirstOrDefault();
                var MngEmp = _context.VehicleRequestMasterLogs.Where(a => a.VehicleRequestMasterId == Id && a.VehicleRequestMasterStatusId == 3).FirstOrDefault();
                var data3 = _context.VehicleRequestMasterLogs.Where(a => a.VehicleRequestMasterId == Id && a.VehicleRequestMasterStatusId == 12).FirstOrDefault();

                string HR_Emp_id2 = "0";
                string HR_Emp_id3 = "0";


                if (data3 is not null)
                {
                    HR_Emp_id2 = data3.CreatedBy;
                    ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id2).Select(a => a.name).ToList();
                    data.SinReceipt = StringExtensions.ConvertNumerals(data3.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (data4 is not null)
                {
                    HR_Emp_id3 = data4.CreatedBy;
                    ViewBag.HR_Employees5 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id3).Select(a => a.name).ToList();
                    data.SinMngManegment = StringExtensions.ConvertNumerals(data4.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }

                if (MngEmp is not null)
                {
                    ViewBag.HR_Employees4 = _context.HR_Employees.Where(a => a.nationalid == MngEmp.CreatedBy).Select(a => a.name).ToList();
                    data.SinMng = StringExtensions.ConvertNumerals(MngEmp.CreationDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                }



                ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == data.NationalID).Select(a => a.name).ToList();
                return View(data);
            }
            catch (Exception e)
            {

            }
            return View();
        }


        public async Task<IActionResult> AllReceiptRequestsCivilianList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 12 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 12 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 12 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 12 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    var CustdysBuDetailsID = _context.Custdys.Include(t => t.Item).Include(t => t.Vehicle).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.VehicleRequestDetailsID == item.Id && x.Active == true && x.BookVehicles == true).FirstOrDefault();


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

                    var CustdysDone = _context.Custdys.Include(t => t.Vehicle).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.VehicleRequestDetailsID == item.Id && x.Active == true && x.BookVehicles == true).ToList();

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

                VehicleRequestMasterByID.VehicleRequestCivilianMasterStatusID = 12;
                VehicleRequestMasterByID.DateForm7 = DateTime.Today;
                var RequestMasterCountForm7 = _context.VehicleRequestMaster.Where(a => a.CreationDate.Year == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.RequestMasters.Where(a => a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.Movment.Where(a => a.MovementSupplyTypeId == 2 && a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count();
                RequestMasterCountForm7 = RequestMasterCountForm7 + 1;
                VehicleRequestMasterByID.NoForm7 = RequestMasterCountForm7.ToString();


                VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
                VehicleRequestMasterLog.VehicleRequestMasterId = VehicleRequestMasterByID.Id;
                VehicleRequestMasterLog.VehicleRequestMasterStatusId = 12;
                VehicleRequestMasterLog.CreationDate = DateTime.Now;
                VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
                _context.Add(VehicleRequestMasterLog);

                _context.SaveChangesAsync();
                Success = 1;
                return Json(new { success = Success });
            }
        }

        public async Task<IActionResult> ReceiptVehicleCivilianAction(long? id)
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

        public async Task<IActionResult> ReceiptVehicleCivilianActionSelected(long id)
        {
            long[] VehicleRequestDetailsIDs = _context.VehicleRequestDetails.Where(a => a.VehicleRequestMasterId == id && (a.VehicleRequestDetailsStatusID == 2 || a.VehicleRequestDetailsStatusID == 3)).Select(a => a.Id).ToArray();

            var data = await _context.Custdys.Include(t => t.Vehicle).Include(t=>t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => VehicleRequestDetailsIDs.Contains(x.VehicleRequestDetailsID) && x.Active == true && x.BookVehicles == true).ToListAsync();

            return View(data);
        }

        public async Task<IActionResult> ReceiptVehicleCivilianActionSelectedDone(long id)
        {
            var data = await _context.Custdys.Include(t => t.Vehicle).Include(t => t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.VehicleRequestDetailsID == id && x.BookVehicles == true).ToListAsync();

            return View(data);
        }

        public async Task<IActionResult> ReceiptVehicleCivilianList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 11 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 11 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 11 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 11 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                }

                return View(data);
            }
        }
        public async Task<IActionResult> QuarterMasterCivilianAction(long? id)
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

        public async Task<IActionResult> QuarterMasterCivilianActionList(int id)
        {
            var data = await _context.VehicleRequestDetails.Include(t => t.Items).Include(t => t.Cars).Include(t => t.CarsCompany).Include(t => t.CategoryCars).Include(t => t.RequestStatusDetails).Where(x => x.VehicleRequestMasterId == id).ToListAsync();
            return View(data);
        }
    
        public async Task<IActionResult> QuarterMasterCivilianActionCustdyList(int Carid, long WarehouseID, long DetailsID)
        {
            var data = await _context.Custdys.Include(t => t.Vehicle).Include(t=>t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.Vehicle.ItemID == Carid && x.WarehouseID == WarehouseID && x.Active == true && x.BookVehicles == false && x.Vehicle.TypeOfUseID == 2).ToListAsync();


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


        public async Task<IActionResult> QuarterMasterCivilianList(int Pages, int Takes, int searchText, string searchval)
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 9 && (x.MJR_ST_ID == hrmjrstid)).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 9 && (x.MJR_ST_ID == hrmjrstid)).OrderBy(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 9 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 9 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderBy(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 9 && (x.MJR_ST_ID == hrmjrstid)).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 9 && (x.MJR_ST_ID == hrmjrstid)).OrderBy(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 9 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 9 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderBy(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 5 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 5 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 5 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 5 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 7 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 7 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 7 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 7 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 7 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 7 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 7 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 7 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 10 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 10 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 10 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 10 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 10 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 10 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 10 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 10 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
        }

        public async Task<IActionResult> DecisionCommitteeCivilList(int Pages, int Takes, int searchText, string searchval)
        {
            var VehiclesCivilCommitteeID = _context.VehiclesCivilCommittee.Where(a => a.NationalID == User.Identity.GetUserName() && a.Active == true).FirstOrDefault();

            if (VehiclesCivilCommitteeID == null)
            {
                return View();
            }

            var VehicleRequestMasterIDs = _context.VehiclesDecisionCivilCommittee.Where(a => a.VehiclesCivilCommitteeID == VehiclesCivilCommitteeID.Id).Select(a => a.VehicleRequestMasterID).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);



                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 5 && x.MJR_ST_ID == VehiclesCivilCommitteeID.MJR_ST_ID).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 5 && x.MJR_ST_ID == VehiclesCivilCommitteeID.MJR_ST_ID).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    if (VehicleRequestMasterIDs.Contains(item.Id) == true)
                    {
                        item.CommitDone = true;
                    }
                    else
                    {
                        item.CommitDone = false;
                    }
                }
                return View(data);

            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 5 && x.MJR_ST_ID == VehiclesCivilCommitteeID.MJR_ST_ID).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 5 && x.MJR_ST_ID == VehiclesCivilCommitteeID.MJR_ST_ID).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    if (VehicleRequestMasterIDs.Length == 0)
                    {
                        item.CommitDone = false;
                    }
                    else if (VehicleRequestMasterIDs.Contains(item.Id) == true)
                    {
                        item.CommitDone = true;
                    }
                    else
                    {
                        item.CommitDone = false;
                    }
                }
                return View(data);

            }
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

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID != 0 && x.NationalID == User.Identity.GetUserName()).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID != 0 && x.NationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                }
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.NationalID == User.Identity.GetUserName() && x.VehicleRequestCivilianMasterStatusID != 0).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.NationalID == User.Identity.GetUserName() && x.VehicleRequestCivilianMasterStatusID != 0).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestCivilianMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                }
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestCivilianMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestCivilianMasterStatus.Where(a => a.Id == item.VehicleRequestCivilianMasterStatusID).Select(i => i.Name).FirstOrDefault();
                }
                return View(data);
            }
            return View();
        }
        private List<DepartmentNode> GetHierarchyToRoot(long? departmentId)
        {
            var hierarchy = new List<DepartmentNode>();

            // البحث بشكل متكرر للأب حتى الوصول إلى الجذر
            while (departmentId != null)
            {
                var currentDepartment = _context.STP_STVW
                    .Where(d => d.STP_ST_ID == departmentId)
                    .Select(d => new DepartmentNode
                    {
                        DepartmentID = d.STP_ST_ID,   // رقم الإدارة
                        DepartmentName = d.NM_A,     // اسم الإدارة
                        ParentID = d.PRNT_ST_ID,      // معرف الأب
                        lvl = d.LVL,                   // مستوى الادارة
                        HR_MJR_ST_ID = d.HR_MJR_ST_ID   // معرف القوة

                    })
                    .FirstOrDefault();

                if (currentDepartment == null)
                    break;

                // إضافة الإدارة الحالية إلى السلسلة
                hierarchy.Add(currentDepartment);

                // تحديث معرف الإدارة إلى معرف الأب
                departmentId = currentDepartment.ParentID;
            }

            // عكس الترتيب بحيث تكون الإدارة الجذرية أولاً
            hierarchy.Reverse();

            return hierarchy;
        }



        public IActionResult NewRequest()
        {
            ViewData["CategoryCarsId"] = new SelectList(_context.CategoryCar, "ID", "Name");
            ViewData["CarCompanyId"] = new SelectList(_context.CarCompany, "ID", "Name");
            ViewData["VehicleUseTypeId"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            ViewData["ItemId"] = new SelectList(_context.Item.Where(e=>e.GroupId==87), "ItemID", "Name");
            long STP_ST_ID = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.stpstid).FirstOrDefault();

            // جلب سلسلة الإدارات
            var hierarchy = GetHierarchyToRoot(STP_ST_ID);

            // جلب الإدارة الحالية للموظف
            var currentDepartment = hierarchy.LastOrDefault();
            // جلب الإدارة الحالية للموظف
            var currentDepartment2 = hierarchy.Where(a => (a.lvl == "2" && a.HR_MJR_ST_ID == 25) || (a.lvl == "3" && a.HR_MJR_ST_ID != 25)).FirstOrDefault();
            ViewBag.currentDepartment2 = currentDepartment2.DepartmentID;
            ViewBag.currentDepartmentName2 = currentDepartment2.DepartmentName;

            // إرسال البيانات إلى الـ View
            ViewBag.Departments = hierarchy;
            //// إعداد القائمة المنسدلة
            //ViewBag.Departments = hierarchy.Select(d => new SelectListItem
            //{
            //    Value = d.DepartmentID.ToString(),
            //    Text = d.DepartmentName
            //    //Selected = currentDepartment != null && d.DepartmentID == currentDepartment.DepartmentID
            //}).ToList();

            // إرسال بيانات الإدارة الحالية (إذا كنت تريد استخدامها)
            ViewBag.CurrentDepartmentName = currentDepartment?.DepartmentName;
            ViewBag.CurrentDepartmentID = currentDepartment?.DepartmentID;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewRequest(VehicleRequestMaster VehicleRequestMasters)
        {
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
            VehicleRequestMasters.VehicleUseTypesID = 2;
            VehicleRequestMasters.CreationDate = DateTime.Now;
            VehicleRequestMasters.CreatedBy = User.Identity.GetUserName();
            VehicleRequestMasters.VehicleRequestCivilianMasterStatusID = 1;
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
                        long Qty = Convert.ToInt64(lines[2]);
                        int ItemId = Convert.ToInt32(lines[3]);
                        int CategoryCarsId = Convert.ToInt32(lines[4]);
                        int CarCompanyID = Convert.ToInt32(lines[5]);
                        int TypeOfUseID = Convert.ToInt32(lines[6]);
                        //var CarCompanyId = _context.Cars.Where(a => a.ID == CarId).Select(a => a.CarCompanyId).FirstOrDefault();

                        vehicleRequestDetails.Quantity = Qty;
                        vehicleRequestDetails.ItemId = ItemId;
                        vehicleRequestDetails.CategoryCarsId = CategoryCarsId;
                        vehicleRequestDetails.CarCompanyId = CarCompanyID;
                        vehicleRequestDetails.VehicleRequestMasterId = VehicleRequestMasters.Id;
                        vehicleRequestDetails.VehicleRequestDetailsStatusID = 1;
                        vehicleRequestDetails.CreatedBy = User.Identity.GetUserName();
                        vehicleRequestDetails.CreationDate = DateTime.Now;
                        vehicleRequestDetails.TypeOfUseID =  TypeOfUseID;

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
            ViewData["CarId"] = new SelectList(_context.Cars, "ID", "Name");
            ViewData["ItemId"] = new SelectList(_context.Item.Where(e => e.GroupId == 87), "ItemID", "Name");



            return RedirectToAction(nameof(MyRequests));
        }


        public async Task<IActionResult> DecisionCommitteeDecisionsCivilList(int id)
        {
            var data = await _context.VehiclesDecisionCivilCommittee.Include(t => t.VehiclesCivilCommittees.VehiclesCivilCommitteeFrom).Where(x => x.VehicleRequestMasterID == id).ToListAsync();
            return View(data);
        }



        public async Task<IActionResult> ConfirmCommitteeVehicalOfficialRequest(int id, int StatusID)
        {

            var Success = 1;
            var VehiclesCivilCommitteeID = _context.VehiclesCivilCommittee.Where(a => a.NationalID == User.Identity.GetUserName() && a.Active == true).FirstOrDefault();
            VehiclesDecisionCivilCommittee vehiclesDecisionCivilCommittee = new VehiclesDecisionCivilCommittee();
            vehiclesDecisionCivilCommittee.VehicleRequestMasterID = id;
            vehiclesDecisionCivilCommittee.VehiclesCivilCommitteeID = VehiclesCivilCommitteeID.Id;
            vehiclesDecisionCivilCommittee.Approved = true;
            vehiclesDecisionCivilCommittee.CreationDate = DateTime.Now;
            vehiclesDecisionCivilCommittee.CreatedBy = User.Identity.GetUserName();
            _context.Add(vehiclesDecisionCivilCommittee);
            await _context.SaveChangesAsync();


            var VehicleRequestMasterBYID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();

            VehicleRequestMasterBYID.CountAccept = VehicleRequestMasterBYID.CountAccept + 1;

            await _context.SaveChangesAsync();

            var VehiclesDecisionCivilCommitteecount = _context.VehiclesDecisionCivilCommittee.Where(a => a.VehicleRequestMasterID == id && a.Approved == true).Count();

            if (VehiclesDecisionCivilCommitteecount >= 5)
            {
                var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();
                VehicleRequestMasterByID.VehicleRequestCivilianMasterStatusID = StatusID;

                await _context.SaveChangesAsync();
                VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
                VehicleRequestMasterLog.VehicleRequestMasterId = id;
                VehicleRequestMasterLog.VehicleRequestMasterStatusId = StatusID;
                VehicleRequestMasterLog.CreationDate = DateTime.Now;
                VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
                _context.Add(VehicleRequestMasterLog);

                await _context.SaveChangesAsync();
                Success = 2;
            }

            return Json(new { success = Success });
        }



        public async Task<IActionResult> RejectCommitteeVehicalOfficialRequest(int id, string Reason, int StatusID)
        {

            var VehiclesCivilCommitteeID = _context.VehiclesCivilCommittee.Include(a => a.VehiclesCivilCommitteeFrom).Where(a => a.NationalID == User.Identity.GetUserName() && a.Active == true).FirstOrDefault();
            VehiclesDecisionCivilCommittee vehiclesDecisionCivilCommittee = new VehiclesDecisionCivilCommittee();
            vehiclesDecisionCivilCommittee.VehicleRequestMasterID = id;
            vehiclesDecisionCivilCommittee.VehiclesCivilCommitteeID = VehiclesCivilCommitteeID.Id;
            vehiclesDecisionCivilCommittee.Reject = true;
            vehiclesDecisionCivilCommittee.ReasonReject = "تم رفض الطلب عن طريق " + VehiclesCivilCommitteeID.VehiclesCivilCommitteeFrom.Name + " بسبب : " + Reason;
            vehiclesDecisionCivilCommittee.CreationDate = DateTime.Now;
            vehiclesDecisionCivilCommittee.CreatedBy = User.Identity.GetUserName();
            _context.Add(vehiclesDecisionCivilCommittee);
            await _context.SaveChangesAsync();


            var VehicleRequestMasterBYID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();

            VehicleRequestMasterBYID.CountReject = VehicleRequestMasterBYID.CountReject + 1;

            await _context.SaveChangesAsync();

            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();


            VehicleRequestMasterByID.VehicleRequestCivilianMasterStatusID = StatusID;
            VehicleRequestMasterByID.ReasonRefuse = "تم رفض الطلب عن طريق " + VehiclesCivilCommitteeID.VehiclesCivilCommitteeFrom.Name + " بسبب : " + Reason;

            await _context.SaveChangesAsync();
            VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
            VehicleRequestMasterLog.VehicleRequestMasterId = id;
            VehicleRequestMasterLog.VehicleRequestMasterStatusId = StatusID;
            VehicleRequestMasterLog.Note = "تم رفض الطلب عن طريق " + VehiclesCivilCommitteeID.VehiclesCivilCommitteeFrom.Name + " بسبب : " + Reason;
            VehicleRequestMasterLog.CreationDate = DateTime.Now;
            VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
            _context.Add(VehicleRequestMasterLog);

            await _context.SaveChangesAsync();

            return Json(new { success = 1 });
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


        public async Task<IActionResult> ConfirmVehicalOfficialRequest(int id, int StatusID)
        {
            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();
            VehicleRequestMasterByID.VehicleRequestCivilianMasterStatusID = StatusID;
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

            if (VehicleRequestMasterByID.NationalID == "1111111111" && StatusID == 11)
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

            VehicleRequestMasterByID.VehicleRequestCivilianMasterStatusID = StatusID;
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

        public async Task<IActionResult> RejectVehicalFromEmpRequest(int id, string Reason, int StatusID)
        {
            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();

            if (VehicleRequestMasterByID.CountRejectFromEmp + 1 == 3)
            {
                StatusID = 9;
                VehicleRequestMasterByID.VehicleRequestCivilianMasterStatusID = StatusID;
                VehicleRequestMasterByID.CountRejectFromEmp = VehicleRequestMasterByID.CountRejectFromEmp + 1;
                VehicleRequestMasterByID.ReasonRefuse = Reason;
                await _context.SaveChangesAsync();
            }
            else
            {
                VehicleRequestMasterByID.VehicleRequestCivilianMasterStatusID = StatusID;
                VehicleRequestMasterByID.CountRejectFromEmp = VehicleRequestMasterByID.CountRejectFromEmp + 1;
                VehicleRequestMasterByID.ReasonRefuse = Reason;

                await _context.SaveChangesAsync();
            }

            var VehicleRequestDetail = _context.VehicleRequestDetails.Where(x => x.VehicleRequestMasterId == id).ToList();

            foreach (var item in VehicleRequestDetail)
            {
                item.VehicleRequestDetailsStatusID = 1;
                item.QuantityApproved = 0;
                item.ReasonRefuse = "";
                var CustdyBook = _context.Custdys.Where(a => a.BookVehicles == true && a.VehicleRequestDetailsID == item.Id).ToList();
                foreach (var item2 in CustdyBook)
                {
                    item2.BookVehicles = false;
                    item2.VehicleRequestDetailsID = 0;

                    VehicleCustdyRejectedFromEmp VehicleCustdyRejectedFromEmps = new VehicleCustdyRejectedFromEmp();
                    VehicleCustdyRejectedFromEmps.CustdyId = item2.ID;
                    VehicleCustdyRejectedFromEmps.CreationDate = DateTime.Now;
                    VehicleCustdyRejectedFromEmps.CreatedBy = User.Identity.GetUserName();

                    _context.Add(VehicleCustdyRejectedFromEmps);
                    await _context.SaveChangesAsync();
                }
            }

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
        public async Task<IActionResult> GetVehicleRequestMaster(int? id, int Isconfirm = 0)
        {
            if (id == null)
            {
                return NotFound();
            }
            var vehicleRequestMaster = await _context.VehicleRequestMaster
                .Include(m => m.VehicleUseTypes)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicleRequestMaster == null)
            {
                return NotFound();
            }

            return Json(new { vehicleRequestMasters = vehicleRequestMaster });
        }


    }
}
