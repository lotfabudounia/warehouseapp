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
    public class VehicleRequestMastersController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;
        private readonly IOptions<AppSettings> appSettings;

        public VehicleRequestMastersController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService, IOptions<AppSettings> app)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _stockService = stockService;
            appSettings = app;
        }

        // GET: Stock/VehicleRequestMasters
        public async Task<IActionResult> Index()
        {
            var stocksDbContext = _context.VehicleRequestMaster.Include(v => v.VehicleUseTypes);
            return View(await stocksDbContext.ToListAsync());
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

       // [ClaimRequirement(ClaimTypes.Role, "Vehicle.AdministrativeApproval")]
        public IActionResult AdministrativeApproval()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

       // [ClaimRequirement(ClaimTypes.Role, "Vehicle.QuarterMaster")]
        public IActionResult QuarterMaster()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }


      //  [ClaimRequirement(ClaimTypes.Role, "Vehicle.ReceiptVehicle")]
        public IActionResult AllReceiptRequests()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> AllReceiptRequestsList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 8 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 8 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 8 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 8 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                }

                return View(data);
            }
        }

      //  [ClaimRequirement(ClaimTypes.Role, "Vehicle.ReceiptVehicle")]
        public IActionResult ReceiptVehicle()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> ReceiptVehicleAction(long? id)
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

        public async Task<IActionResult> ReceiptVehicleActionSelected(long id)
        {
            long[] VehicleRequestDetailsIDs = _context.VehicleRequestDetails.Where(a => a.VehicleRequestMasterId == id && (a.VehicleRequestDetailsStatusID == 2 || a.VehicleRequestDetailsStatusID == 3)).Select(a => a.Id).ToArray();

            var data = await _context.Custdys.Include(t => t.Vehicle).Include(t=>t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => VehicleRequestDetailsIDs.Contains(x.VehicleRequestDetailsID) && x.Active == true && x.BookVehicles == true).ToListAsync();

            return View(data);
        }

        public async Task<IActionResult> ReceiptVehicleActionSelectedDone(long id)
        { 
            var data = await _context.Custdys.Include(t => t.Vehicle).Include(t=> t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.VehicleRequestDetailsID == id && x.BookVehicles == true).ToListAsync();

            return View(data);
        }

        public async Task<IActionResult> ReceiptVehicleList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 7 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 7 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 7 && WarehouseIDs.Contains(x.FromWarehouseID)).Count();
                var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 7 && WarehouseIDs.Contains(x.FromWarehouseID)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                        Custdys.WarehouseID = VehicleRequestMasterByID.ToWarehouseID;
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

                VehicleRequestMasterByID.VehicleRequestOfficialMasterStatusID = 8;
                VehicleRequestMasterByID.DateForm7 = DateTime.Today;
                var RequestMasterCountForm7 = _context.VehicleRequestMaster.Where(a => a.CreationDate.Year == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.RequestMasters.Where(a => a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count() + _context.Movment.Where(a => a.MovementSupplyTypeId == 2 && a.FinanceYear == DateTime.Today.Year && a.NoForm7 != null).Count();
                RequestMasterCountForm7 = RequestMasterCountForm7 + 1;
                VehicleRequestMasterByID.NoForm7 = RequestMasterCountForm7.ToString();
                 

                VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
                VehicleRequestMasterLog.VehicleRequestMasterId = VehicleRequestMasterByID.Id;
                VehicleRequestMasterLog.VehicleRequestMasterStatusId = 8;
                VehicleRequestMasterLog.CreationDate = DateTime.Now;
                VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
                _context.Add(VehicleRequestMasterLog);

                _context.SaveChangesAsync();
                Success = 1;
                return Json(new { success = Success });
            }
        }

        public async Task<IActionResult> MyVehicleRequestDetailsList(int id)
        {
            var data = await _context.VehicleRequestDetails.Include(t => t.VehicleRequestMaster).Include(t=>t.Items).Include(t => t.CarsCompany).
                Include(t => t.CategoryCars).Include(t => t.RequestStatusDetails).Include(t=>t.VehicleUseTypes).Where(x => x.VehicleRequestMasterId == id).ToListAsync();
            return View(data);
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

        public int GetManeger(long STP_ST_ID)
        {
            int? hrempid = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).Select(a => a.managerId).FirstOrDefault();

            //string NationalIdMNG = _context.HR_Employees.Where(a => a.stpstid == STP_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

            if (hrempid == -1)
            {
                for (int i = 0; i < 10; i++)
                {
                    int? PRNT_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).Select(a => a.PRNT_ST_ID).FirstOrDefault();
                    int? NationalIdMNGPrnt = _context.STP_STVW.Where(a => a.STP_ST_ID == PRNT_ST_ID).Select(a => a.managerId).FirstOrDefault();

                    if (NationalIdMNGPrnt is not null)
                    {
                        hrempid = NationalIdMNGPrnt;
                        i = 10;
                    }
                    else
                    {
                        STP_ST_ID = Convert.ToInt64(PRNT_ST_ID);
                    }
                }
            }

            return (int)hrempid;
        }

        public async Task<IActionResult> GetEmpData()
        {
            var HR_Employee = await _context.HR_Employees
                .FirstOrDefaultAsync(m => m.nationalid == User.Identity.GetUserName());
            if (HR_Employee == null)
            {
                return NotFound();
            }
            int NationalIdMNG = GetManeger(HR_Employee.stpstid);

            if (NationalIdMNG > 0)
            {
                var HR_EmployeesMng = _context.HR_Employees.Where(a => a.nationalid == NationalIdMNG.ToString()).FirstOrDefault();
                if (HR_EmployeesMng is not null)
                {
                    HR_Employee.ManagerName = HR_EmployeesMng.hrgrdname + " / " + HR_EmployeesMng.name;
                    HR_Employee.ManagerID = HR_EmployeesMng.nationalid;
                    HR_Employee.ManagerFlage = 1;
                }
                else
                {
                    HR_Employee.ManagerFlage = 0;
                }
            }
            else
            {
                HR_Employee.ManagerFlage = 0;
            }

            return Json(new { hR_Employee = HR_Employee });
        }
        public JsonResult GetEmployeeInfo(int RequestBeneficiarysID, int currentDepartment2)
        {
            string UserName = User.Identity.GetUserName();
            var Data = _context.HR_Employees.Where(a => a.nationalid == EF.Functions.Collate(UserName, "SQL_Latin1_General_CP1_CI_AS")).FirstOrDefault();
            if (RequestBeneficiarysID == 3)
            {
                Data.CountOfRequest = _context.RequestMasters.Where(a => a.NationalID == UserName && a.RequestBeneficiaryID == 3 && a.StatusID != 4 && a.StatusID != 5 && a.StatusID != 6 && a.StatusID != 7 && a.StatusID != 8).Count();
            }
            else
            {
                Data.CountOfRequest = _context.RequestMasters.Where(a => a.NationalID == UserName && a.RequestBeneficiaryID != 3 && a.StatusID != 4 && a.StatusID != 5 && a.StatusID != 6 && a.StatusID != 7 && a.StatusID != 8).Count();
                // string NationalIdMNG = GetManeger(Data.stpstid);
                int NationalIdMNG = GetManeger(currentDepartment2);
                if (NationalIdMNG > 0)
                {
                    var HR_EmployeesMng = _context.HR_Employees.Where(a => a.hrempid == NationalIdMNG).FirstOrDefault();
                    if (HR_EmployeesMng is not null)
                    {
                        Data.ManagerName = HR_EmployeesMng.hrgrdname + " / " + HR_EmployeesMng.name;
                        Data.ManagerID = HR_EmployeesMng.nationalid;
                        Data.ManagerFlage = 1;
                    }
                    else
                    {
                        Data.ManagerFlage = 0;
                    }
                }
                else
                {
                    Data.ManagerFlage = 0;
                }
            }



            return Json(Data);
        }
        public async Task<IActionResult> ApproveCarIDQuantity(int id, long Quantity)
        {
            var VehicleRequestDetails = _context.VehicleRequestDetails.Where(a => a.Id == id).FirstOrDefault();

            int StatusID = 0;
            if(VehicleRequestDetails.Quantity == Quantity)
            {
                StatusID = 2;
            }
            else
            {
                StatusID = 3;
            } 
            VehicleRequestDetails.VehicleRequestDetailsStatusID = StatusID;
            VehicleRequestDetails.QuantityApproved = Quantity;

            await _context.SaveChangesAsync();
            VehicleRequestDetailsLogs VehicleRequestDetailsLog = new VehicleRequestDetailsLogs();
            VehicleRequestDetailsLog.VehicleRequestDetailsId = id;
            VehicleRequestDetailsLog.VehicleRequestStatusId = StatusID;
            VehicleRequestDetailsLog.OldQuantity = 0;
            VehicleRequestDetailsLog.NewQuantity = Quantity;
            VehicleRequestDetailsLog.CreationDate = DateTime.Now;
            VehicleRequestDetailsLog.CreatedBy = User.Identity.GetUserName();
            _context.Add(VehicleRequestDetailsLog);

            await _context.SaveChangesAsync();

            return Json(new { success = StatusID });
        }


        public async Task<IActionResult> RejectCarID(int id, string ResonReject)
        {
            var VehicleRequestDetails = _context.VehicleRequestDetails.Where(a => a.Id == id).FirstOrDefault();

            int StatusID = 4; 
            VehicleRequestDetails.VehicleRequestDetailsStatusID = StatusID;
            VehicleRequestDetails.ReasonRefuse = ResonReject;

            await _context.SaveChangesAsync();
            VehicleRequestDetailsLogs VehicleRequestDetailsLog = new VehicleRequestDetailsLogs();
            VehicleRequestDetailsLog.VehicleRequestDetailsId = id;
            VehicleRequestDetailsLog.VehicleRequestStatusId = StatusID;
            VehicleRequestDetailsLog.OldQuantity = 0;
            VehicleRequestDetailsLog.NewQuantity = 0;
            VehicleRequestDetailsLog.Note = ResonReject;
            VehicleRequestDetailsLog.CreationDate = DateTime.Now;
            VehicleRequestDetailsLog.CreatedBy = User.Identity.GetUserName();
            _context.Add(VehicleRequestDetailsLog);

            await _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }

        public async Task<IActionResult> ConfirmVehicalOfficialRequest(int id, int StatusID)
        {
            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault(); 
            VehicleRequestMasterByID.VehicleRequestOfficialMasterStatusID = StatusID;

            await _context.SaveChangesAsync();
            VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
            VehicleRequestMasterLog.VehicleRequestMasterId = id;
            VehicleRequestMasterLog.VehicleRequestMasterStatusId = StatusID;
            VehicleRequestMasterLog.CreationDate = DateTime.Now;
            VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
            _context.Add(VehicleRequestMasterLog);

            await _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }

        public async Task<IActionResult> RejectVehicalOfficialRequest(int id,string Reason,int StatusID)
        { 
            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(a => a.Id == id).FirstOrDefault();

            VehicleRequestMasterByID.VehicleRequestOfficialMasterStatusID = StatusID;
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


        public async Task<IActionResult> QuarterMasterAction(long? id)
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

            if(VehicleRequestMasterByID.FromWarehouseID == 0)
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

        public async Task<IActionResult> QuarterMasterActionList(int id)
        {
            var data = await _context.VehicleRequestDetails.Include(t=>t.Items).Include(t => t.CarsCompany).Include(t => t.CategoryCars).Include(t => t.RequestStatusDetails).Where(x => x.VehicleRequestMasterId == id).ToListAsync();
            return View(data);
        }
        public async Task<IActionResult> QuarterMasterActionCustdyList(int Carid,long WarehouseID,long DetailsID)
        { 
            var data = await _context.Custdys.Include(t => t.Vehicle).Include(t=>t.Item).Include(t => t.Vehicle.Car).Include(t => t.Vehicle.CarColor).Where(x => x.Vehicle.ItemID == Carid && x.WarehouseID == WarehouseID && x.Active == true && x.BookVehicles == false && x.Vehicle.TypeOfUseID == 1).ToListAsync();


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
         
        public JsonResult BookCustdyCarByID(long DetailsID,int CustdyID,long FromWarehouseID)
        {
            var Success = 0;
             
            var VehicleRequestDetailsByID = _context.VehicleRequestDetails.Where(x => x.Id == DetailsID).FirstOrDefault();
            var CustdyCount = _context.Custdys.Where(x => x.VehicleRequestDetailsID == DetailsID && x.BookVehicles == true).Count();

            if (VehicleRequestDetailsByID.QuantityApproved == CustdyCount)
            { 
                Success = 2;
            }
            else
            {
                var CustdysByID = _context.Custdys.Where(x => x.ID == CustdyID).FirstOrDefault();
                CustdysByID.BookVehicles = true;
                CustdysByID.VehicleRequestDetailsID = DetailsID;
                _context.SaveChanges();
                 
                var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(x => x.Id == VehicleRequestDetailsByID.VehicleRequestMasterId).FirstOrDefault();
                if(VehicleRequestMasterByID.FromWarehouseID == 0)
                {
                    VehicleRequestMasterByID.FromWarehouseID = FromWarehouseID;
                    _context.SaveChanges();
                }

                Success = 1;
            } 
            return Json(new { success = Success });
        }


        public JsonResult ActionReject(long ID,string RejectReason)
        {

            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(x => x.Id == ID).FirstOrDefault();
            var VehicleRequestDetails = _context.VehicleRequestDetails.Where(x => x.VehicleRequestMasterId == ID).ToList();

            foreach (var item in VehicleRequestDetails)
            {
                var VehicleRequestDetailsByID = _context.VehicleRequestDetails.Where(a => a.Id == item.Id).FirstOrDefault();

                VehicleRequestDetailsByID.QuantityApproved = 0;
                VehicleRequestDetailsByID.VehicleRequestDetailsStatusID = 4;

                _context.SaveChanges();

                var CustdysByDeitailsID = _context.Custdys.Where(a => a.VehicleRequestDetailsID == item.Id).FirstOrDefault();

                if(CustdysByDeitailsID is not null)
                { 
                    CustdysByDeitailsID.VehicleRequestDetailsID = 0;
                    CustdysByDeitailsID.BookVehicles = false;
                    _context.SaveChanges();
                }

            }

            VehicleRequestMasterByID.ReasonRefuse = RejectReason;
            VehicleRequestMasterByID.VehicleRequestOfficialMasterStatusID = 6; 
            _context.SaveChanges();

            VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
            VehicleRequestMasterLog.VehicleRequestMasterId = ID;
            VehicleRequestMasterLog.VehicleRequestMasterStatusId = 6;
            VehicleRequestMasterLog.Note = RejectReason;
            VehicleRequestMasterLog.CreationDate = DateTime.Now;
            VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
            _context.Add(VehicleRequestMasterLog);
            _context.SaveChanges();

            return Json(new { success = 1 });
        }
         
        public JsonResult ActionToWarehouse(long ID,int StatusID)
        {
            var Success = 1;
            var VehicleRequestMasterByID = _context.VehicleRequestMaster.Where(x => x.Id == ID).FirstOrDefault();
            var VehicleRequestDetailsCount = _context.VehicleRequestDetails.Where(x => x.VehicleRequestMasterId == ID && (x.VehicleRequestDetailsStatusID == 2 || x.VehicleRequestDetailsStatusID == 3)).Count();

            var VehicleRequestDetails = _context.VehicleRequestDetails.Where(x => x.VehicleRequestMasterId == ID && (x.VehicleRequestDetailsStatusID == 2 || x.VehicleRequestDetailsStatusID == 3)).ToList();

            int FlagCount = 0;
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
                if(StatusID == 11)
                {
                    string activateCode = GenerateRandomInt(1000, 9999).ToString();
                    VehicleRequestMasterByID.ActivateCode = activateCode;
                    VehicleRequestMasterByID.VehicleRequestOfficialMasterStatusID = StatusID;
                    VehicleRequestMasterByID.VehicleRequestCivilianMasterStatusID = StatusID;
                }
                else
                { 
                    VehicleRequestMasterByID.VehicleRequestCivilianMasterStatusID = StatusID;
                }
                 
                _context.SaveChanges();

                VehicleRequestMasterLogs VehicleRequestMasterLog = new VehicleRequestMasterLogs();
                VehicleRequestMasterLog.VehicleRequestMasterId = ID;
                VehicleRequestMasterLog.VehicleRequestMasterStatusId = StatusID;
                VehicleRequestMasterLog.CreationDate = DateTime.Now;
                VehicleRequestMasterLog.CreatedBy = User.Identity.GetUserName();
                _context.Add(VehicleRequestMasterLog);
                _context.SaveChanges();

                if(VehicleRequestMasterByID.NationalID == "1111111111" && StatusID == 11)
                {
                    VehicleRequestMasterByID.FromWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == VehicleRequestMasterByID.FromWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();

                    var HR_EMP = _context.HR_Employees.Where(x => x.nationalid == VehicleRequestMasterByID.NationalID).FirstOrDefault();
                    SendMessage(" تم تحديد كمية المركبات التي تم طلبها من قبلكم وبإمكانك الآن التوجه ل" + VehicleRequestMasterByID.FromWarehouseName + " لإستلامها عن طريق تسليم كود التحقق " + VehicleRequestMasterByID.ActivateCode + " لأمين المستودع ", HR_EMP.mobail);


                } 
                //else if (VehicleRequestMasterByID.NationalID == "1111111111" && StatusID == 8)
                //{
                //    VehicleRequestMasterByID.FromWarehouseName = _context.Warehouse.Where(a => a.WarehouseID == VehicleRequestMasterByID.FromWarehouseID).Select(a => a.WarehouseName).FirstOrDefault();

                //    var HR_EMP = _context.HR_Employees.Where(x => x.nationalid == VehicleRequestMasterByID.NationalID).FirstOrDefault();
                //    SendMessage(" تم تحديد كمية المركبات التي تم طلبها من قبلكم وبإمكانك الآن الدخول للنظام لإتمام الإجراء  ", HR_EMP.mobail);

                //}
            }
             
            return Json(new { success = Success });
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
            //
            RICHSMS Sendsms = new RICHSMS();
            string[] Numbers = { PhoneNumbers };
            await Sendsms.SendSMSToList("FSF-it", Numbers, MassegeBody);
            return true;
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

                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID != 0 && x.NationalID == User.Identity.GetUserName()).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID != 0 && x.NationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }
                    return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.NationalID == User.Identity.GetUserName() && x.VehicleRequestOfficialMasterStatusID != 0).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.NationalID == User.Identity.GetUserName() && x.VehicleRequestOfficialMasterStatusID != 0).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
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
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }
                    return View(data);
                }
                else
                {
                    if (Pages == 1)
                        skip = 0;
                    else
                        skip = ((Pages - 1) * Takes);
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 1 && x.ManagerNationalID == User.Identity.GetUserName()).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }
                    return View(data);
                } 
            return View();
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

                if (hrmjrstid == 1)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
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

                if (hrmjrstid == 1)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 3 && x.MJR_ST_ID == hrmjrstid).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 3 && x.STP_ST_ID_LVL1 == STP_ST_LVL1).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                } 
            }
        }


        public async Task<IActionResult> QuarterMasterList(int Pages, int Takes, int searchText, string searchval)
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

                if (hrmjrstid == 1)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 5 && (x.MJR_ST_ID == hrmjrstid || x.TransferRequest == true)).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 5 && (x.MJR_ST_ID == hrmjrstid || x.TransferRequest == true)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1 && x.TransferRequest == false).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.Id == Convert.ToInt32(searchval.Trim()) && x.VehicleRequestOfficialMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1 && x.TransferRequest == false).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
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

                if (hrmjrstid == 1)
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 5 && (x.MJR_ST_ID == hrmjrstid || x.TransferRequest == true)).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 5 && (x.MJR_ST_ID == hrmjrstid || x.TransferRequest == true)).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
                else
                {
                    total = _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1 && x.TransferRequest == false).Count();
                    var data = await _context.VehicleRequestMaster.Include(t => t.VehicleUseTypes).Where(x => x.VehicleRequestOfficialMasterStatusID == 5 && x.STP_ST_ID_LVL1 == STP_ST_LVL1 && x.TransferRequest == false).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                    foreach (var item in data)
                    {
                        item.StatusName = _context.VehicleRequestOfficialMasterStatus.Where(a => a.Id == item.VehicleRequestOfficialMasterStatusID).Select(i => i.Name).FirstOrDefault();
                    }

                    return View(data);
                }
            }
        }

    
        public JsonResult GetCarId(int Id,int CategoryCarsId)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.Cars.Where(y => y.CarCompanyId == Id && y.CarCategoryId== CategoryCarsId).Select(c => new
            {
                ID = c.ID,
                Text = c.Name
            });


            return Json(ranks);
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
            // ViewData["CarId"] = new SelectList(_context.Cars, "ID", "Name");
            ViewData["ItemId"] = new SelectList(_context.Item.Where(e => e.GroupId == 87), "ItemID", "Name");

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
            VehicleRequestMasters.VehicleUseTypesID = 1;
            VehicleRequestMasters.CreationDate = DateTime.Now;
            VehicleRequestMasters.CreatedBy = User.Identity.GetUserName();
            VehicleRequestMasters.VehicleRequestOfficialMasterStatusID = 1;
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
            ViewData["ItemId"] = new SelectList(_context.Item.Where(e => e.GroupId == 87), "ItemID", "Name");



            return RedirectToAction(nameof(MyRequests));
        }

        // GET: Stock/VehicleRequestMasters/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicleRequestMaster = await _context.VehicleRequestMaster
                .Include(v => v.VehicleUseTypes)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicleRequestMaster == null)
            {
                return NotFound();
            }

            return View(vehicleRequestMaster);
        }

        // GET: Stock/VehicleRequestMasters/Create
        public IActionResult Create()
        {
            ViewData["VehicleUseTypesID"] = new SelectList(_context.VehicleUseTypes, "ID", "Name");
            return View();
        }

        // POST: Stock/VehicleRequestMasters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,VehicleUseTypesID,VehicleRequestOfficialMasterStatusID,VehicleRequestCivilianMasterStatusID,ReasonRefuse,RequestForWarehouse,ToWarehouseID,FromWarehouseID,TransferRequest,CreatedBy,CreationDate,ModifiedBy,ModifiedDate")] VehicleRequestMaster vehicleRequestMaster)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vehicleRequestMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["VehicleUseTypesID"] = new SelectList(_context.VehicleUseTypes, "ID", "Name", vehicleRequestMaster.VehicleUseTypesID);
            return View(vehicleRequestMaster);
        }

        // GET: Stock/VehicleRequestMasters/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicleRequestMaster = await _context.VehicleRequestMaster.FindAsync(id);
            if (vehicleRequestMaster == null)
            {
                return NotFound();
            }
            ViewData["VehicleUseTypesID"] = new SelectList(_context.VehicleUseTypes, "ID", "Name", vehicleRequestMaster.VehicleUseTypesID);
            return View(vehicleRequestMaster);
        }

        // POST: Stock/VehicleRequestMasters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,VehicleUseTypesID,VehicleRequestOfficialMasterStatusID,VehicleRequestCivilianMasterStatusID,ReasonRefuse,RequestForWarehouse,ToWarehouseID,FromWarehouseID,TransferRequest,CreatedBy,CreationDate,ModifiedBy,ModifiedDate")] VehicleRequestMaster vehicleRequestMaster)
        {
            if (id != vehicleRequestMaster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vehicleRequestMaster);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehicleRequestMasterExists(vehicleRequestMaster.Id))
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
            ViewData["VehicleUseTypesID"] = new SelectList(_context.VehicleUseTypes, "ID", "Name", vehicleRequestMaster.VehicleUseTypesID);
            return View(vehicleRequestMaster);
        }

        // GET: Stock/VehicleRequestMasters/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicleRequestMaster = await _context.VehicleRequestMaster
                .Include(v => v.VehicleUseTypes)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicleRequestMaster == null)
            {
                return NotFound();
            }

            return View(vehicleRequestMaster);
        }

        // POST: Stock/VehicleRequestMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var vehicleRequestMaster = await _context.VehicleRequestMaster.FindAsync(id);
            _context.VehicleRequestMaster.Remove(vehicleRequestMaster);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VehicleRequestMasterExists(long id)
        {
            return _context.VehicleRequestMaster.Any(e => e.Id == id);
        }
    }
}
