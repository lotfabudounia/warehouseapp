using Dapper;
using Main.Services.Common;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PgdPlatformSystems.Areas.Stock.Models;
using PgdPlatformSystems.Models;
using PgdPlatformSystems.Services;
using Stocks.Services.Commn;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;


namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    [Authorize]
    public class ReturnRequestMastersController : Controller
    {


        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;
        private readonly IOptions<AppSettings> appSettings;

        public ReturnRequestMastersController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService, IOptions<AppSettings> app)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _stockService = stockService;
            appSettings = app;
        }
        public IActionResult MyRequestItemsReturn()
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
        public IActionResult ReturnWarehouseManagerApproval()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        public IActionResult AuthorityApproval()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        // [ClaimRequirement(ClaimTypes.Role, "Return.Storekeeper")]
        public IActionResult DeliveryToWarehouse()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        //  [ClaimRequirement(ClaimTypes.Role, "Return.MaintenanceReceipt")]
        public IActionResult MaintenanceReceipt()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Return.MaintenanceReceipt")]
        public IActionResult MaintenanceManager()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Return.DestroyItems")]
        public IActionResult DestroyItems()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Return.TechnicalSpecialist")]
        public IActionResult TechnicalSpecialist()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Return.Storekeeper")]
        public IActionResult SelectionExaminationCommittee()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Return.Storekeeper")]
        public IActionResult ChooseReturnDate()
        {
            ViewData["HoursTableID"] = new SelectList(_context.HoursTable, "ID", "Name");
            ViewData["HowReturnID"] = new SelectList(_context.HowReturn, "ID", "Name");
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        //  [ClaimRequirement(ClaimTypes.Role, "Return.CheckCommittee")]
        public IActionResult ActionItemStatus()
        {
            ViewData["ReturnRequestDetailsStatusID"] = new SelectList(_context.ReturnRequestDetailsStatus, "ID", "Name");
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public IActionResult CommitteeCheck()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public JsonResult GetReasonsReturn(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.ReasonsReturn.Select(c => new
            {
                ID = c.ID,
                Text = c.Name
            });
            return Json(ranks);
        }

        // GET: Stock/ReturnRequestMasters/Create
        public IActionResult Create()
        {

            int[] GroupIDs = _context.Custdys.Include(a => a.Item).Where(a => a.NationalID == User.Identity.GetUserName() && a.Active == true && a.WarehouseID == 0).Select(a => a.Item.GroupId).ToArray();
            long STP_ST_ID = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.stpstid).FirstOrDefault();
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse.Where(a => a.WarehouseNatureID == 4), "WarehouseID", "WarehouseName");
            ViewData["RequestBeneficiaryID"] = new SelectList(_context.RequestBeneficiarys, "Id", "BeneficiaryName");
            ViewData["ReasonsReturnID"] = new SelectList(_context.ReasonsReturn, "ID", "Name");
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["ItemsGroupID"] = new SelectList(_context.ItemsGroup.Where(x => GroupIDs.Contains(x.Id)), "Id", "ItemsGroupName");
            ViewData["ItemDescriptionId"] = new SelectList(_context.ItemDescriptions, "ID", "Description");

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

        // وظيفة مساعدة لجلب الإدارات من المستوى الحالي إلى الجذر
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

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.ManagerNationalID == User.Identity.GetUserName() && x.StatusID == 1).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.ManagerNationalID == User.Identity.GetUserName() && x.StatusID == 1).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ManagerNationalID == User.Identity.GetUserName() && x.StatusID == 1).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ManagerNationalID == User.Identity.GetUserName() && x.StatusID == 1).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }
        public async Task<IActionResult> ReturnWarehouseManagerApprovalList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 4 && a.Active == true).Select(a => a.WarehouseID).ToArray();

            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && (WarehouseIDs.Contains(x.WarehouseID)) && x.StatusID == 12).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && (WarehouseIDs.Contains(x.WarehouseID)) && x.StatusID == 12).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => (WarehouseIDs.Contains(x.WarehouseID)) && x.StatusID == 12).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => (WarehouseIDs.Contains(x.WarehouseID)) && x.StatusID == 12).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }
        public async Task<IActionResult> AuthorityApprovalList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 14).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 14).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 14).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 14).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }

        public async Task<IActionResult> ChooseReturnDateList(int Pages, int Takes, int searchText, string searchval)
        {
            //long[] WarehouseIDs = _context.Warehouse.Where(a => a.WarehouseNatureID == 4).Select(a => a.WarehouseID).ToArray();
            //long[] WarehouseReturnIDs = _context.WarehouseOfficial.Where(a => WarehouseIDs.Contains(a.WarehouseID) && a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                //total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && WarehouseReturnIDs.Contains(x.WarehouseID) && x.StatusID == 2).Count();
                //var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && WarehouseReturnIDs.Contains(x.WarehouseID) && x.StatusID == 2).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 2).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 2).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                //total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => WarehouseReturnIDs.Contains(x.WarehouseID) && x.StatusID == 2).Count();
                //var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => WarehouseReturnIDs.Contains(x.WarehouseID) && x.StatusID == 2).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 2).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 2).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }


        public async Task<IActionResult> DeliveryToWarehouseList(int Pages, int Takes, int searchText, string searchval)
        {
            long[] WarehouseIDs = _context.Warehouse.Where(a => a.WarehouseNatureID == 4).Select(a => a.WarehouseID).ToArray();
            long[] WarehouseReturnIDs = _context.WarehouseOfficial.Where(a => WarehouseIDs.Contains(a.WarehouseID) && a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 5 && WarehouseReturnIDs.Contains(x.WarehouseID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 5 && WarehouseReturnIDs.Contains(x.WarehouseID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 5 && WarehouseReturnIDs.Contains(x.WarehouseID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 5 && WarehouseReturnIDs.Contains(x.WarehouseID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }

        public async Task<IActionResult> MaintenanceReceiptList(int Pages, int Takes, int searchText, string searchval)
        {
            int[] ReturnRequestMastersIDs = _context.ReturnRequestDetails.Where(a => a.StatusID == 3).Select(a => a.ReturnRequestMastersID).ToArray();
            long[] warehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 12).Select(a => a.WarehouseID).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && (x.MaintenanceMasterStatusId == 1 || x.MaintenanceMasterStatusId == 2) && ReturnRequestMastersIDs.Contains(x.ID) && warehouseIDs.Contains(x.WarehouseID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && (x.MaintenanceMasterStatusId == 1 || x.MaintenanceMasterStatusId == 2) && ReturnRequestMastersIDs.Contains(x.ID) && warehouseIDs.Contains(x.WarehouseID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && (x.MaintenanceMasterStatusId == 1 || x.MaintenanceMasterStatusId == 2) && ReturnRequestMastersIDs.Contains(x.ID) && warehouseIDs.Contains(x.WarehouseID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && (x.MaintenanceMasterStatusId == 1 || x.MaintenanceMasterStatusId == 2) && ReturnRequestMastersIDs.Contains(x.ID) && warehouseIDs.Contains(x.WarehouseID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }


        public async Task<IActionResult> MaintenanceManagerList(int Pages, int Takes, int searchText, string searchval)
        {
            int[] ReturnRequestMastersIDs = _context.ReturnRequestDetails.Where(a => a.StatusID == 3 && a.MaintenanceDetailsStatusId == 3).Select(a => a.ReturnRequestMastersID).ToArray();
            long[] warehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.WarehouseOfficialTypeID == 12).Select(a => a.WarehouseID).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && (x.MaintenanceMasterStatusId == 3 || x.MaintenanceMasterStatusId == 4) && ReturnRequestMastersIDs.Contains(x.ID) && warehouseIDs.Contains(x.WarehouseID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && (x.MaintenanceMasterStatusId == 3 || x.MaintenanceMasterStatusId == 4) && ReturnRequestMastersIDs.Contains(x.ID) && warehouseIDs.Contains(x.WarehouseID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && (x.MaintenanceMasterStatusId == 3 || x.MaintenanceMasterStatusId == 4) && ReturnRequestMastersIDs.Contains(x.ID) && warehouseIDs.Contains(x.WarehouseID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && (x.MaintenanceMasterStatusId == 3 || x.MaintenanceMasterStatusId == 4) && ReturnRequestMastersIDs.Contains(x.ID) && warehouseIDs.Contains(x.WarehouseID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }

       
        public async Task<IActionResult> DestroyItemsList(int Pages, int Takes, int searchText, string searchval)
        {
            int[] ReturnRequestMastersIDs = _context.ReturnRequestDetails.Where(a => a.StatusID == 5 && a.DestroyDetailsStatusId==0).Select(a => a.ReturnRequestMastersID).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && ReturnRequestMastersIDs.Contains(x.ID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && ReturnRequestMastersIDs.Contains(x.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && ReturnRequestMastersIDs.Contains(x.ID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && ReturnRequestMastersIDs.Contains(x.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }

        public async Task<IActionResult> TechnicalSpecialistList(int Pages, int Takes, int searchText, string searchval)
        {
            int[] ReturnRequestMastersIDs = _context.ReturnRequestDetails.Where(a => a.StatusID == 3 && (a.MaintenanceDetailsStatusId == 2 || a.MaintenanceDetailsStatusId == 4) && a.TechnicalSpecialistNationalId == User.Identity.GetUserName()).Select(a => a.ReturnRequestMastersID).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);


                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && x.MaintenanceMasterStatusId == 3 && ReturnRequestMastersIDs.Contains(x.ID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.StatusID == 9 && x.MaintenanceMasterStatusId == 3 && ReturnRequestMastersIDs.Contains(x.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && x.MaintenanceMasterStatusId == 3 && ReturnRequestMastersIDs.Contains(x.ID)).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.StatusID == 9 && x.MaintenanceMasterStatusId == 3 && ReturnRequestMastersIDs.Contains(x.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }

        public async Task<IActionResult> SelectionExaminationCommitteeList(int Pages, int Takes, int searchText, string searchval)
        {

            long[] WarehouseIDs = _context.Warehouse.Where(a => a.WarehouseNatureID == 4).Select(a => a.WarehouseID).ToArray();
            long[] WarehouseReturnIDs = _context.WarehouseOfficial.Where(a => WarehouseIDs.Contains(a.WarehouseID) && a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.HoursTable).Include(t => t.HoursTable2).Include(t => t.HowReturn).Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && (WarehouseReturnIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111") && x.StatusID == 3).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.HoursTable).Include(t => t.HoursTable2).Include(t => t.HowReturn).Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && (WarehouseReturnIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111") && x.StatusID == 3).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                foreach (var item in data)
                {
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item.NationalID).FirstOrDefault();
                    item.FullName = HR_Employees.name;
                }

                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.HoursTable).Include(t => t.HoursTable2).Include(t => t.HowReturn).Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => (WarehouseReturnIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111") && x.StatusID == 3).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.HoursTable).Include(t => t.HoursTable2).Include(t => t.HowReturn).Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => (WarehouseReturnIDs.Contains(x.WarehouseID) || User.Identity.GetUserName() == "1111111111") && x.StatusID == 3).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();

                foreach (var item2 in data)
                {
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item2.NationalID).FirstOrDefault();
                    item2.FullName = HR_Employees.name;
                }

                return View(data);
            }
        }

        public async Task<IActionResult> MyRequestItemsReturnList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.NationalID == User.Identity.GetUserName()).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.NationalID == User.Identity.GetUserName()).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.NationalID == User.Identity.GetUserName()).Count();
                var data = await _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Include(t => t.RequestBeneficiarys).Where(x => x.NationalID == User.Identity.GetUserName()).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }


        public IActionResult ActionItemStatusMasterList(int id, int OrderNumber)
        {
            ViewData["ReturnRequestDetailsStatusID"] = new SelectList(_context.ReturnRequestDetailsStatus, "ID", "Name");
            if (id != 0 && OrderNumber == 0)
            {
                var data = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Where(a => a.StatusID == 4 && a.ID == id && (a.NationalIdCommittee == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();

                foreach (var item in data)
                {
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item.NationalID).FirstOrDefault();
                    item.FullName = HR_Employees.name;
                    var HR_Employees2 = _context.HR_Employees.Where(x => x.nationalid == item.NationalIdCommittee).FirstOrDefault();
                    item.NationalNameCommittee = HR_Employees2.name;
                }
                return View(data);
            }
            else if (id == 0 && OrderNumber != 0)
            {
                var data = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Where(a => a.StatusID == 4 && a.ID == OrderNumber && (a.NationalIdCommittee == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
                foreach (var item2 in data)
                {
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item2.NationalID).FirstOrDefault();
                    item2.FullName = HR_Employees.name;
                    var HR_Employees2 = _context.HR_Employees.Where(x => x.nationalid == item2.NationalIdCommittee).FirstOrDefault();
                    item2.NationalNameCommittee = HR_Employees2.name;
                }
                return View(data);
            }
            else
            {
                var data = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Where(a => a.StatusID == 4 && (a.NationalIdCommittee == User.Identity.GetUserName() || User.Identity.GetUserName() == "1111111111")).ToList();
                foreach (var item3 in data)
                {
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item3.NationalID).FirstOrDefault();
                    item3.FullName = HR_Employees.name;
                    var HR_Employees2 = _context.HR_Employees.Where(x => x.nationalid == item3.NationalIdCommittee).FirstOrDefault();
                    item3.NationalNameCommittee = HR_Employees2.name;
                }
                return View(data);
            }
        }


        public IActionResult CommitteeCheckMasterList(int id, int OrderNumber)
        {
            int[] RequestIDs = _context.ReturnRequestCommittee.Where(a => a.NationalID == User.Identity.GetUserName() && !a.Approved && !a.Rejected && a.ReturnRequestMasters.StatusID == 10).Select(a => a.ReturnRequestMastersID).ToArray();


            if (id != 0 && OrderNumber == 0)
            {
                var data = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Where(a => a.StatusID != 4 && a.StatusID != 3 && (RequestIDs.Contains(a.ID) || User.Identity.GetUserName() == "1111111111") && (a.ID == id || id == 0)).ToList();

                foreach (var item in data)
                {
                    item.ApprovedCount = _context.ReturnRequestCommittee.Where(x => x.ReturnRequestMastersID == item.ID && x.Approved == true).Count();
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item.NationalID).FirstOrDefault();
                    item.FullName = HR_Employees.name;
                    var HR_Employees2 = _context.HR_Employees.Where(x => x.nationalid == item.NationalIdCommittee).FirstOrDefault();
                    item.NationalNameCommittee = HR_Employees2.name;
                }
                return View(data);
            }
            else if (id == 0 && OrderNumber != 0)
            {
                var data = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Where(a => a.StatusID != 4 && a.StatusID != 3 && a.ID == OrderNumber && (RequestIDs.Contains(a.ID) || User.Identity.GetUserName() == "1111111111")).ToList();
                foreach (var item2 in data)
                {
                    item2.ApprovedCount = _context.ReturnRequestCommittee.Where(x => x.ReturnRequestMastersID == item2.ID && x.Approved == true).Count();
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item2.NationalID).FirstOrDefault();
                    item2.FullName = HR_Employees.name;
                    var HR_Employees2 = _context.HR_Employees.Where(x => x.nationalid == item2.NationalIdCommittee).FirstOrDefault();
                    item2.NationalNameCommittee = HR_Employees2.name;
                }
                return View(data);
            }
            else
            {
                var data = _context.ReturnRequestMaster.Include(t => t.returnRequestMasterStatus).Where(a => a.StatusID != 4 && a.StatusID != 3 && (RequestIDs.Contains(a.ID) || User.Identity.GetUserName() == "1111111111")).ToList();
                foreach (var item3 in data)
                {
                    item3.ApprovedCount = _context.ReturnRequestCommittee.Where(x => x.ReturnRequestMastersID == item3.ID && x.Approved == true).Count();
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item3.NationalID).FirstOrDefault();
                    item3.FullName = HR_Employees.name;
                    var HR_Employees2 = _context.HR_Employees.Where(x => x.nationalid == item3.NationalIdCommittee).FirstOrDefault();
                    item3.NationalNameCommittee = HR_Employees2.name;
                }
                return View(data);
            }
        }

        public JsonResult CheckItems(int id)
        {
            var dataCount = _context.ReturnRequestDetails.Where(a => a.ReturnRequestMastersID == id && a.StatusID == 1).Count();
            var success = 1;

            if (dataCount > 0)
            {
                success = 2;
            }

            return Json(new { success });
        }


        public IActionResult ActionItemStatusDetailsList(int id)
        {
            ViewData["ReturnRequestDetailsStatusID"] = new SelectList(_context.ReturnRequestDetailsStatus, "ID", "Name");
            var data = _context.ReturnRequestDetails.Include(t => t.returnRequestDetailsStatus).Include(t => t.ReturnRequestMasters.returnRequestMasterStatus).Include(t => t.Custdys).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item).Where(a => a.ReturnRequestMastersID == id).ToList();
            return View(data);
        }

        public IActionResult CommitteeCheckDetailsList(int id)
        {
            var data = _context.ReturnRequestDetails.Include(t => t.returnRequestDetailsStatus).Include(t => t.ReturnRequestMasters.returnRequestMasterStatus).Include(t => t.Custdys).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item).Where(a => a.ReturnRequestMastersID == id).ToList();
            return View(data);
        }

        public IActionResult MaintenanceReceiptDetailstList(int id)
        {
            var data = _context.ReturnRequestDetails.Include(t => t.returnRequestDetailsStatus).Include(t => t.MaintenanceDetailsStatus).Include(t => t.ReturnRequestMasters.returnRequestMasterStatus).Include(t => t.Custdys).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item).Where(a => a.ReturnRequestMastersID == id && a.StatusID == 3).ToList();

            foreach (var item2 in data)
            {
                if (item2.TechnicalSpecialistNationalId is not null)
                {
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item2.TechnicalSpecialistNationalId).FirstOrDefault();
                    item2.TechnicalSpecialistName = HR_Employees.name;
                }
            }

            return View(data);
        }

        public IActionResult MaintenanceManagerDetailsList(int id)
        {
            var data = _context.ReturnRequestDetails.Include(t => t.returnRequestDetailsStatus).Include(t => t.MaintenanceDetailsStatus).Include(t => t.ReturnRequestMasters.returnRequestMasterStatus).Include(t => t.Custdys).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item).Where(a => a.ReturnRequestMastersID == id && a.StatusID == 3).ToList();

            foreach (var item2 in data)
            {
                if (item2.TechnicalSpecialistNationalId is not null)
                {
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item2.TechnicalSpecialistNationalId).FirstOrDefault();
                    item2.TechnicalSpecialistName = HR_Employees.name;
                }
            }

            return View(data);
        }

        public IActionResult DestroyItemsDetailsList(int id)
        {
            var data = _context.ReturnRequestDetails.Include(t => t.returnRequestDetailsStatus).Include(t => t.MaintenanceDetailsStatus).Include(t => t.ReturnRequestMasters.returnRequestMasterStatus).Include(t => t.Custdys).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item).Where(a => a.ReturnRequestMastersID == id && a.StatusID == 5).ToList();

            return View(data);
        }

        public IActionResult TechnicalSpecialistDetailsList(int id)
        {
            var data = _context.ReturnRequestDetails.Include(t => t.returnRequestDetailsStatus).Include(t => t.MaintenanceDetailsStatus).Include(t => t.ReturnRequestMasters.returnRequestMasterStatus).Include(t => t.Custdys).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item).Where(a => a.ReturnRequestMastersID == id && a.StatusID == 3 && a.TechnicalSpecialistNationalId == User.Identity.GetUserName()).ToList();

            foreach (var item2 in data)
            {
                if (item2.TechnicalSpecialistNationalId is not null)
                {
                    var HR_Employees = _context.HR_Employees.Where(x => x.nationalid == item2.TechnicalSpecialistNationalId).FirstOrDefault();
                    item2.TechnicalSpecialistName = HR_Employees.name;
                }
            }

            return View(data);
        }

        public JsonResult ActionDetails(int RequestID, int ReturnRequestDetailsStatusID)
        {
            var ReturnRequestDetails = _context.ReturnRequestDetails.Where(x => x.ID == RequestID).FirstOrDefault();
            ReturnRequestDetails.StatusID = ReturnRequestDetailsStatusID;
            _context.SaveChangesAsync();
            return Json(new { success = 1 });
        }

        //public string GetManeger(int STP_ST_ID)
        //{
        //    string NationalIdMNG = _context.HR_Employees.Where(a => a.stpstid == STP_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

        //    if (NationalIdMNG is null || NationalIdMNG == User.Identity.GetUserName())
        //    {
        //        for (int i = 0; i < 10; i++)
        //        {
        //            int? PRNT_ST_ID = _context.STP_STVW.Where(a => a.STP_ST_ID == STP_ST_ID).Select(a => a.PRNT_ST_ID).FirstOrDefault();
        //            string NationalIdMNGPrnt = _context.HR_Employees.Where(a => a.stpstid == PRNT_ST_ID && a.ismanager == true).Select(a => a.nationalid).FirstOrDefault();

        //            if (NationalIdMNG is not null)
        //            {
        //                NationalIdMNG = NationalIdMNGPrnt;
        //                i = 10;
        //            }
        //        }
        //    }
        //    return NationalIdMNG;
        //}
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
        //public JsonResult GetEmployeeInfo()
        //{
        //    string UserName = User.Identity.GetUserName();
        //    var Data = _context.HR_Employees.Where(a => a.nationalid == UserName).FirstOrDefault();
        //    Data.CountOfRequest = _context.ReturnRequestMaster.Where(a => a.NationalID == UserName && a.StatusID != 6 && a.StatusID != 7 && a.StatusID != 8 && a.StatusID != 9 && a.StatusID != 11).Count();

        //    string NationalIdMNG = GetManeger(Data.stpstid);

        //    if (NationalIdMNG is not null)
        //    {
        //        var HR_EmployeesMng = _context.HR_Employees.Where(a => a.nationalid == NationalIdMNG).FirstOrDefault();
        //        if (HR_EmployeesMng is not null)
        //        {
        //            Data.ManagerName = HR_EmployeesMng.hrgrdname + " / " + HR_EmployeesMng.name;
        //            Data.ManagerID = HR_EmployeesMng.nationalid;
        //            Data.ManagerFlage = 1;
        //        }
        //        else
        //        {
        //            Data.ManagerFlage = 0;
        //        }
        //    }
        //    else
        //    {
        //        Data.ManagerFlage = 0;
        //    }

        //    return Json(Data);
        //}
        public JsonResult GetEmployeeInfo(int currentDepartment2)
        {
            string UserName = User.Identity.GetUserName();
            var Data = _context.HR_Employees.Where(a => a.nationalid == UserName).FirstOrDefault();
            Data.CountOfRequest = _context.ReturnRequestMaster.Where(a => a.NationalID == UserName && a.StatusID != 6 && a.StatusID != 7 && a.StatusID != 8 && a.StatusID != 9 && a.StatusID != 11).Count();

            //   int NationalIdMNG = GetManeger(currentDepartment2);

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

            return Json(Data);
        }

        public JsonResult selectionItem(int Custdyid, int ItemIDToBookAll, int RequestBeneficiaryID, int reasonsReturnID)
        {
            List<StartInsertMovement> StartInsertMovements = new List<StartInsertMovement>();
            int CountItems = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(Global.ConnectionString))
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserName", User.Identity.GetUserName());
                    parameters.Add("@Custdyid", Custdyid);
                    parameters.Add("@ItemID", ItemIDToBookAll);
                    parameters.Add("@RequestBeneficiaryID", RequestBeneficiaryID);
                    parameters.Add("@ReasonsReturnID", reasonsReturnID);
                    if (con.State == ConnectionState.Closed) con.Open();
                    var oRequests = con.Query<StartInsertMovement>("BookItemsToReturn", parameters, commandType: CommandType.StoredProcedure).ToList();
                    if (oRequests != null && oRequests.Count() > 0)
                    {
                        StartInsertMovements = oRequests.ToList();
                    }
                }
            }
            catch (Exception e)
            {
            }
            return Json(new { success = 1 });
        }

        public JsonResult UnselectionItem(int Custdyid)
        {
            var CustdysSelection2 = _context.Custdys.Where(x => x.ID == Custdyid).FirstOrDefault();
            CustdysSelection2.FlagReturn = 0;
            CustdysSelection2.ReasonsReturnID = 0;
            _context.SaveChangesAsync();
            return Json(new { success = 1 });
        }

        public async Task<JsonResult> ConfermTrackItems(int ID)
        {
            var ReturnRequestMaster1 = await _context.ReturnRequestMaster
               .FirstOrDefaultAsync(x => x.ID == ID);

            if (ReturnRequestMaster1 == null)
                return Json(new { success = 0, message = "الطلب غير موجود" });

            ReturnRequestMaster1.StatusID = 10;

            ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
            ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster1.ID;
            ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestMasterLogs.StatusID = 10;
            ReturnRequestMasterLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestMasterLogs);
            await _context.SaveChangesAsync();

            return Json(new { success = 1 });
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

        public async Task<JsonResult> ApprovalReturnDate(int RequestID, string ReturnDateH, int FromHoursID, int ToHoursID, int HowReturnID)
        {
            var ReturnRequestMaster1 = _context.ReturnRequestMaster.Include(x => x.Warehouse).Include(x => x.HowReturn).Where(x => x.ID == RequestID).FirstOrDefault();
            ReturnRequestMaster1.StatusID = 3;
            ReturnRequestMaster1.ReturnDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(ReturnDateH));
            ReturnRequestMaster1.ReturnDateH = ReturnDateH;
            ReturnRequestMaster1.FromHourID = FromHoursID;
            ReturnRequestMaster1.ToHourID = ToHoursID;
            ReturnRequestMaster1.HowReturnID = HowReturnID;

            ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
            ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster1.ID;
            ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestMasterLogs.StatusID = 3;
            ReturnRequestMasterLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestMasterLogs);
            await _context.SaveChangesAsync();
            ReturnRequestMaster1 = _context.ReturnRequestMaster.Include(x => x.Warehouse).Include(x => x.HowReturn).Where(x => x.ID == RequestID).FirstOrDefault();

            if (ReturnRequestMaster1.Mobail is not null && ReturnRequestMaster1.Mobail.Length == 10)
            {
                SendMessage(" عزيزي مقدم طلب ارجاع أصناف تم تحديد موعد الإرجاع بتاريخ " + ReturnRequestMaster1.ReturnDateH + " لدى " + ReturnRequestMaster1.Warehouse.WarehouseName + " عن طريق : " + ReturnRequestMaster1.HowReturn.Name, ReturnRequestMaster1.Mobail);
            }
            return Json(new { success = 1 });
        }

        public IActionResult ReturnRequestCommitteeList(int id)
        {
            var data = _context.ReturnRequestCommittee.Where(a => a.ReturnRequestMastersID == id);
            return View(data);
        }

        public JsonResult AddCommitteeOneOfList(int RequestID, string NationalIDH)
        {
            var ReturnRequestCommitteeCount = _context.ReturnRequestCommittee.Where(x => x.ReturnRequestMastersID == RequestID).Count();
            var FoundNationalID = _context.ReturnRequestCommittee.Where(x => x.ReturnRequestMastersID == RequestID && x.NationalID == NationalIDH).Count();
            var FoundNationalIDCommittee = _context.ReturnRequestMaster.Where(x => x.ID == RequestID && x.NationalIdCommittee == NationalIDH).Count();

            if (ReturnRequestCommitteeCount == 3)
            {
                return Json(new { success = 2 });
            }
            else if (FoundNationalID > 0)
            {
                return Json(new { success = 3 });
            }
            else if (FoundNationalIDCommittee > 0)
            {
                return Json(new { success = 4 });
            }
            else
            {

                var EmpName = _context.HR_Employees.Where(x => x.nationalid == NationalIDH).FirstOrDefault();
                ReturnRequestCommittee ReturnRequestCommitteeAdd = new ReturnRequestCommittee();
                ReturnRequestCommitteeAdd.CreatedBy = User.Identity.GetUserName();
                ReturnRequestCommitteeAdd.CreationDate = DateTime.Now;
                ReturnRequestCommitteeAdd.NationalID = NationalIDH;
                ReturnRequestCommitteeAdd.Name = EmpName.name;
                ReturnRequestCommitteeAdd.LevelName = EmpName.hrgrdname;
                ReturnRequestCommitteeAdd.Mobail = EmpName.mobail;
                ReturnRequestCommitteeAdd.ReturnRequestMastersID = RequestID;
                _context.Add(ReturnRequestCommitteeAdd);
                _context.SaveChangesAsync();
                return Json(new { success = 1 });
            }
        }


        public JsonResult DeleteCommittees(int ID)
        {
            var ReturnRequestCommitteeByID = _context.ReturnRequestCommittee.Where(x => x.ID == ID).FirstOrDefault();
            _context.Remove(ReturnRequestCommitteeByID);
            _context.SaveChangesAsync();
            return Json(new { success = 1 });
        }

        public JsonResult ApprovalSelectionCommittee(int RequestID, string NationalIDH)
        {
            var ReturnRequestMaster1 = _context.ReturnRequestMaster.Where(x => x.ID == RequestID).FirstOrDefault();
            var EmpName = _context.HR_Employees.Where(x => x.nationalid == NationalIDH).Select(a => a.name).FirstOrDefault();
            ReturnRequestMaster1.NationalIdCommittee = NationalIDH;
            ReturnRequestMaster1.NameCommittee = EmpName;
            _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }

        public JsonResult ApprovalRequestToCommittee(int RequestID)
        {
            var ReturnRequestCommitteeCount = _context.ReturnRequestCommittee.Where(x => x.ReturnRequestMastersID == RequestID).Count();
            var ReturnRequestMaster1 = _context.ReturnRequestMaster.Where(x => x.ID == RequestID).FirstOrDefault();

            if (ReturnRequestCommitteeCount != 3)
            {
                return Json(new { success = 3 });
            }

            if (ReturnRequestMaster1.NationalIdCommittee is null)
            {
                return Json(new { success = 2 });
            }

            ReturnRequestMaster1.StatusID = 4;
            _context.SaveChangesAsync();

            ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
            ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster1.ID;
            ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestMasterLogs.StatusID = 4;
            ReturnRequestMasterLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestMasterLogs);
            _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }


        public JsonResult MaintenanceDetailsApproval(int MaintenanceDetailsID, string NationalIDH)
        {
            var Success = 0;
            var ReturnRequestDetailsByID = _context.ReturnRequestDetails.Where(x => x.ID == MaintenanceDetailsID).FirstOrDefault();
            ReturnRequestDetailsByID.MaintenanceDetailsStatusId = 2;
            ReturnRequestDetailsByID.TechnicalSpecialistNationalId = NationalIDH;
            _context.SaveChangesAsync();

            ReturnRequestDetailsLog ReturnRequestDetailsLogs = new ReturnRequestDetailsLog();
            ReturnRequestDetailsLogs.ReturnRequestDetailsID = MaintenanceDetailsID;
            ReturnRequestDetailsLogs.MaintenanceStatussId = 2;
            ReturnRequestDetailsLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestDetailsLogs.StatusID = 3;
            ReturnRequestDetailsLogs.TechnicalSpecialistNationalId = NationalIDH;
            ReturnRequestDetailsLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestDetailsLogs);
            _context.SaveChangesAsync();

            Success = ReturnRequestDetailsByID.ReturnRequestMastersID;
            return Json(new { success = Success });
        }

        public JsonResult ApproveMaintenanceItem(int MaintenanceDetailsID)
        {
            var Success = 0;
            var ReturnRequestDetailsByID = _context.ReturnRequestDetails.Where(x => x.ID == MaintenanceDetailsID).FirstOrDefault();
            ReturnRequestDetailsByID.MaintenanceDetailsStatusId = 5;
            _context.SaveChangesAsync();

            ReturnRequestDetailsLog ReturnRequestDetailsLogs = new ReturnRequestDetailsLog();
            ReturnRequestDetailsLogs.ReturnRequestDetailsID = MaintenanceDetailsID;
            ReturnRequestDetailsLogs.MaintenanceStatussId = 5;
            ReturnRequestDetailsLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestDetailsLogs.StatusID = 3;
            ReturnRequestDetailsLogs.TechnicalSpecialistNationalId = ReturnRequestDetailsByID.TechnicalSpecialistNationalId;
            ReturnRequestDetailsLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestDetailsLogs);
            _context.SaveChangesAsync();

            Success = ReturnRequestDetailsByID.ReturnRequestMastersID;
            return Json(new { success = Success });
        }

        public async Task<IActionResult> DestroyItemDone(int DetailsID)
        {
            var Success = 0;
            var ReturnRequestDetailsByID = _context.ReturnRequestDetails.Where(x => x.ID == DetailsID).FirstOrDefault();
            ReturnRequestDetailsByID.DestroyDetailsStatusId = 1;
            await _context.SaveChangesAsync();

            try
            {
                ReturnRequestDetailsLog ReturnRequestDetailsLogs = new ReturnRequestDetailsLog();
                ReturnRequestDetailsLogs.NationalID = User.Identity.GetUserName();
                ReturnRequestDetailsLogs.ReturnRequestDetailsID = DetailsID;
                ReturnRequestDetailsLogs.StatusID = 5;
                ReturnRequestDetailsLogs.Notes = "تم إتلاف الصنف";
                ReturnRequestDetailsLogs.CreateDate = DateTime.Now;
                _context.Add(ReturnRequestDetailsLogs);
                await _context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                var s = e;
            }



            var Custdys1 = _context.Custdys.Where(x => x.ID == ReturnRequestDetailsByID.CustdyId2).FirstOrDefault();
            Custdys1.ItemStatusID = 8;
            Custdys1.ModifiedBy = User.Identity.GetUserName();
            Custdys1.ModifiedDate = DateTime.Now;
             await _context.SaveChangesAsync();


            Success = ReturnRequestDetailsByID.ReturnRequestMastersID;
            return Json(new { success = Success });
        }

        public JsonResult RejectMaintenanceItem(int MaintenanceDetailsID, string RejectReason)
        {
            var Success = 0;
            var ReturnRequestDetailsByID = _context.ReturnRequestDetails.Where(x => x.ID == MaintenanceDetailsID).FirstOrDefault();
            ReturnRequestDetailsByID.MaintenanceDetailsStatusId = 4;
            ReturnRequestDetailsByID.RejectReason = RejectReason;
            _context.SaveChangesAsync();

            ReturnRequestDetailsLog ReturnRequestDetailsLogs = new ReturnRequestDetailsLog();
            ReturnRequestDetailsLogs.ReturnRequestDetailsID = MaintenanceDetailsID;
            ReturnRequestDetailsLogs.MaintenanceStatussId = 4;
            ReturnRequestDetailsLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestDetailsLogs.StatusID = 3;
            ReturnRequestDetailsLogs.Notes = RejectReason;
            ReturnRequestDetailsLogs.TechnicalSpecialistNationalId = ReturnRequestDetailsByID.TechnicalSpecialistNationalId;
            ReturnRequestDetailsLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestDetailsLogs);
            _context.SaveChangesAsync();

            Success = ReturnRequestDetailsByID.ReturnRequestMastersID;
            return Json(new { success = Success });
        }


        public JsonResult MaintenanceItemByIDDone(int MaintenanceDetailsID, long RepairCost, long ApproximatePrice, string RepairDescription, long ShelfLife)
        {
            var Success = 0;
            var ReturnRequestDetailsByID = _context.ReturnRequestDetails.Where(x => x.ID == MaintenanceDetailsID).FirstOrDefault();
            ReturnRequestDetailsByID.MaintenanceDetailsStatusId = 3;
            ReturnRequestDetailsByID.RepairCost = RepairCost;
            ReturnRequestDetailsByID.ApproximatePrice = ApproximatePrice;
            ReturnRequestDetailsByID.RepairDescription = RepairDescription;
            ReturnRequestDetailsByID.ShelfLife = ShelfLife;
            _context.SaveChangesAsync();

            ReturnRequestDetailsLog ReturnRequestDetailsLogs = new ReturnRequestDetailsLog();
            ReturnRequestDetailsLogs.ReturnRequestDetailsID = MaintenanceDetailsID;
            ReturnRequestDetailsLogs.MaintenanceStatussId = 3;
            ReturnRequestDetailsLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestDetailsLogs.StatusID = 3;
            ReturnRequestDetailsLogs.TechnicalSpecialistNationalId = ReturnRequestDetailsByID.TechnicalSpecialistNationalId;
            ReturnRequestDetailsLogs.RepairCost = RepairCost;
            ReturnRequestDetailsLogs.ApproximatePrice = ApproximatePrice;
            ReturnRequestDetailsLogs.RepairDescription = RepairDescription;
            ReturnRequestDetailsLogs.ShelfLife = ShelfLife;
            ReturnRequestDetailsLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestDetailsLogs);
            _context.SaveChangesAsync();

            Success = ReturnRequestDetailsByID.ReturnRequestMastersID;
            return Json(new { success = Success });
        }


        public JsonResult SendTechnicalSpecialist(int MasterByID)
        {
            var ReturnRequestMaster = _context.ReturnRequestMaster.Where(a => a.ID == MasterByID).FirstOrDefault();
            var ReturnRequestDetails = _context.ReturnRequestDetails.Where(a => a.ReturnRequestMastersID == MasterByID && a.TechnicalSpecialistNationalId == null && a.StatusID == 3).Count();

            if (ReturnRequestDetails == 0)
            {
                ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();

                ReturnRequestMaster.MaintenanceMasterStatusId = 3;
                ReturnRequestMaster.ModifiedBy = User.Identity.GetUserName();
                ReturnRequestMaster.ModifiedDate = DateTime.Now;


                ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster.ID;
                ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
                ReturnRequestMasterLogs.StatusID = 9;
                ReturnRequestMasterLogs.MaintenanceStatusID = 3;
                ReturnRequestMasterLogs.CreateDate = DateTime.Now;
                _context.Add(ReturnRequestMasterLogs);
                _context.SaveChanges();

                return Json(true);
            }
            else
            {
                return Json(false);
            }
        }

        public JsonResult SendToWarehouseManager(int MasterByID)
        {
            var ReturnRequestMaster = _context.ReturnRequestMaster.Where(a => a.ID == MasterByID).FirstOrDefault();
            var ReturnRequestDetails = _context.ReturnRequestDetails.Where(a => a.ReturnRequestMastersID == MasterByID && a.MaintenanceDetailsStatusId == 5 && a.StatusID == 3).Count();

            if (ReturnRequestDetails != 0)
            {
                ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();

                ReturnRequestMaster.MaintenanceMasterStatusId = 4;
                ReturnRequestMaster.ModifiedBy = User.Identity.GetUserName();
                ReturnRequestMaster.ModifiedDate = DateTime.Now;


                ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster.ID;
                ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
                ReturnRequestMasterLogs.StatusID = 9;
                ReturnRequestMasterLogs.MaintenanceStatusID = 4;
                ReturnRequestMasterLogs.CreateDate = DateTime.Now;
                _context.Add(ReturnRequestMasterLogs);
                _context.SaveChanges();


                var ReturnRequestDetails1 = _context.ReturnRequestDetails.Where(x => x.ReturnRequestMastersID == MasterByID && x.MaintenanceDetailsStatusId == 5 && x.StatusID == 3).ToList();
                foreach (var item in ReturnRequestDetails1)
                {
                    var Custdys1 = _context.Custdys.Where(x => x.ID == item.CustdyId2).FirstOrDefault();
                    Custdys1.ItemStatusID = 7;
                    _context.SaveChangesAsync();
                }


                return Json(true);
            }
            else
            {
                return Json(false);
            }
        }

        public JsonResult ApprovalDone(int RequestID)
        {
            var ReturnRequestMaster1 = _context.ReturnRequestMaster.Where(x => x.ID == RequestID).FirstOrDefault();
            ReturnRequestMaster1.StatusID = 12;

            ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
            ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster1.ID;
            ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestMasterLogs.StatusID = 12;
            ReturnRequestMasterLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestMasterLogs);
            _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }
        public JsonResult ManagerApprovalDone(int RequestID)
        {
            var ReturnRequestMaster1 = _context.ReturnRequestMaster.Where(x => x.ID == RequestID).FirstOrDefault();
            ReturnRequestMaster1.StatusID = 2;

            ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
            ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster1.ID;
            ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestMasterLogs.StatusID = 2;
            ReturnRequestMasterLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestMasterLogs);
            _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }
        public JsonResult AuthorityApprovalDone(int RequestID)
        {
            var ReturnRequestMaster1 = _context.ReturnRequestMaster.Where(x => x.ID == RequestID).FirstOrDefault();
            ReturnRequestMaster1.StatusID = 5;

            ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
            ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster1.ID;
            ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestMasterLogs.StatusID = 5;
            ReturnRequestMasterLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestMasterLogs);
            _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }

        public JsonResult ManagerReject(int RequestID, string ResonReject, int statusId)
        {
            var ReturnRequestMaster1 = _context.ReturnRequestMaster.Where(x => x.ID == RequestID).FirstOrDefault();
            ReturnRequestMaster1.StatusID = statusId;
            ReturnRequestMaster1.ReasonReject = ResonReject;
            _context.SaveChangesAsync();

            ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
            ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster1.ID;
            ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestMasterLogs.StatusID = statusId;
            ReturnRequestMasterLogs.CreateDate = DateTime.Now;
            ReturnRequestMasterLogs.ReasonReject = ResonReject;
            _context.Add(ReturnRequestMasterLogs);
            _context.SaveChangesAsync();

            var ReturnRequestDetails1 = _context.ReturnRequestDetails.Where(x => x.ReturnRequestMastersID == RequestID).ToList();
            foreach (var item in ReturnRequestDetails1)
            {
                var Custdys1 = _context.Custdys.Where(x => x.ID == item.CustdyID).FirstOrDefault();
                Custdys1.FlagReturn = 0;
                Custdys1.RequestBeneficiaryID = 0;
                _context.SaveChangesAsync();
            }

            return Json(new { success = 1 });
        }

        public async Task<JsonResult> ApprovalCommittee(int RequestID)
        {
            var ReturnRequestCommitteeApprove = _context.ReturnRequestCommittee.Where(x => x.ReturnRequestMastersID == RequestID && x.NationalID == User.Identity.GetUserName()).FirstOrDefault();
            ReturnRequestCommitteeApprove.Approved = true;
            ReturnRequestCommitteeApprove.Rejected = false;
            ReturnRequestCommitteeApprove.ActionDate = DateTime.Now;
            await _context.SaveChangesAsync();


            var CountApprove = _context.ReturnRequestCommittee.Where(x => x.ReturnRequestMastersID == RequestID && x.Approved == true).Count();
            if (CountApprove == 3)
            {
                var ReturnRequestMaster1 = _context.ReturnRequestMaster.Where(x => x.ID == RequestID).FirstOrDefault();
                ReturnRequestMaster1.StatusID = 14;

                ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
                ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster1.ID;
                ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
                ReturnRequestMasterLogs.StatusID = 14;
                ReturnRequestMasterLogs.CreateDate = DateTime.Now;
                _context.Add(ReturnRequestMasterLogs);
                await _context.SaveChangesAsync();
                return Json(new { success = 2 });
            }
            else
            {
                return Json(new { success = 1 });
            }
        }


        public JsonResult RejectCommittee(int RequestID, string ResonReject)
        {
            var ReturnRequestCommitteeApprove = _context.ReturnRequestCommittee.Where(x => x.ReturnRequestMastersID == RequestID && x.NationalID == User.Identity.GetUserName()).FirstOrDefault();
            ReturnRequestCommitteeApprove.Rejected = true;
            ReturnRequestCommitteeApprove.Approved = false;
            ReturnRequestCommitteeApprove.ReasonRejected = ResonReject;
            ReturnRequestCommitteeApprove.ActionDate = DateTime.Now;

            var ReturnRequestMaster1 = _context.ReturnRequestMaster.Where(x => x.ID == RequestID).FirstOrDefault();
            ReturnRequestMaster1.StatusID = 11;
            ReturnRequestMaster1.ReasonReject = ResonReject;
            _context.SaveChangesAsync();

            ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
            ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster1.ID;
            ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestMasterLogs.StatusID = 11;
            ReturnRequestMasterLogs.CreateDate = DateTime.Now;
            ReturnRequestMasterLogs.ReasonReject = ResonReject;
            _context.Add(ReturnRequestMasterLogs);
            _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }


        public async Task<IActionResult> RequestDetails(int? id, int Isconfirm = 0)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ReturnRequestMaster = await _context.ReturnRequestMaster
                .Include(m => m.returnRequestMasterStatus)
                .Include(m => m.RequestBeneficiarys)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (ReturnRequestMaster == null)
            {
                return NotFound();
            }
            var Data = await _context.HR_Employees.Where(a => a.nationalid == ReturnRequestMaster.NationalID).ToListAsync();

            return Json(new { returnrequestmaster = ReturnRequestMaster, ComsOfficer = Data });
        }


        public async Task<IActionResult> DeliveryToWarehouseAction(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ReturnRequestMaster = await _context.ReturnRequestMaster.FindAsync(id);
            if (ReturnRequestMaster == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            if (ReturnRequestMaster.WarehouseID == 0)
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseID == ReturnRequestMaster.WarehouseID), "WarehouseID", "WarehouseName");
            }

            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(ReturnRequestMaster);
        }

        public async Task<IActionResult> MaintenanceReceiptAction(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ReturnRequestMaster = await _context.ReturnRequestMaster.FindAsync(id);
            if (ReturnRequestMaster == null)
            {
                return NotFound();
            }

            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            if (ReturnRequestMaster.WarehouseID == 0)
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseID == ReturnRequestMaster.WarehouseID), "WarehouseID", "WarehouseName");
            }

            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(ReturnRequestMaster);
        }

        public IActionResult DeliveryToWarehouseActionList(int id)
        {
            var data = _context.ReturnRequestDetails.Where(x => x.ReturnRequestMastersID == id).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item.ItemsGroup).Include(t => t.Custdys.Item).ToList();

            return View(data);
        }

        public IActionResult MaintenanceReceiptActionList(int id)
        {
            var data = _context.ReturnRequestDetails.Where(x => x.ReturnRequestMastersID == id && x.StatusID==3).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item.ItemsGroup).Include(t => t.Custdys.Item).ToList();

            return View(data);
        }

        public JsonResult DeliveryToWarehouseActionByBarCode(int id, string barCode)
        {
            var data = _context.ReturnRequestDetails.Where(x => x.ReturnRequestMastersID == id && x.Custdys.BarCodeInternal.Replace("/", "") == barCode.Replace("/", "") && x.FlagInventoryWarehouse == false).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item.ItemsGroup).Include(t => t.Custdys.Item).FirstOrDefault();
            var success = 1;
            if (data is null)
            {
                success = 2;
            }
            else
            {
                data.FlagInventoryWarehouse = true;
                _context.SaveChangesAsync();
            }

            return Json(new { success });
        }

        public JsonResult FlagInventoryMaintenanceByBarCode(int id, string barCode)
        {
            var data = _context.ReturnRequestDetails.Where(x => x.ReturnRequestMastersID == id && x.Custdys.BarCodeInternal.Replace("/", "") == barCode.Replace("/", "") && x.FlagInventoryMaintenance == false).Include(t => t.ReturnRequestMasters).Include(t => t.Custdys.Item.ItemsGroup).Include(t => t.Custdys.Item).FirstOrDefault();
            var success = 1;
            if (data is null)
            {
                success = 2;
            }
            else
            {
                data.FlagInventoryMaintenance = true;
                _context.SaveChangesAsync();
            }

            return Json(new { success });
        }

        public JsonResult ActionDeliveryToWarehouse(int id)
        {
            var ReturnRequestMaster = _context.ReturnRequestMaster.Where(a => a.ID == id).FirstOrDefault();
            var ReturnRequestDetails = _context.ReturnRequestDetails.Where(a => a.ReturnRequestMastersID == id && a.FlagInventoryWarehouse == false).Count();
            long[] WarehouseReturnIDs = _context.WarehouseOfficial.Where(a => a.WarehouseID == ReturnRequestMaster.WarehouseID && a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();

            if (WarehouseReturnIDs is null)
            {
                return Json(false);
            }
            else if (ReturnRequestDetails == 0)
            {
                ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();

                ReturnRequestMaster.StatusID = 9;
                ReturnRequestMaster.ModifiedBy = User.Identity.GetUserName();
                ReturnRequestMaster.ModifiedDate = DateTime.Now;


                ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster.ID;
                ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
                ReturnRequestMasterLogs.StatusID = 9;
                ReturnRequestMasterLogs.CreateDate = DateTime.Now;
                _context.Add(ReturnRequestMasterLogs);

                var ReturnRequestDetailsSave = _context.ReturnRequestDetails.Include(a => a.returnRequestDetailsStatus).Include(a => a.ReturnRequestMasters).Include(a => a.Custdys).Where(a => a.ReturnRequestMastersID == id && a.FlagInventoryWarehouse == true).ToList();

                foreach (var item in ReturnRequestDetailsSave)
                {
                    ItemQuantities ItemQuantitie = new ItemQuantities();
                    ItemQuantitie.TypeID = 3;
                    ItemQuantitie.ItemId = Convert.ToInt32(item.Custdys.ItemID);
                    ItemQuantitie.AttributeIds = item.Custdys.AttributeIds;
                    ItemQuantitie.AttributeNames = item.Custdys.AttributeNames;
                    ItemQuantitie.WarehouseID = item.ReturnRequestMasters.WarehouseID;
                    ItemQuantitie.NationalID = User.Identity.GetUserName();
                    ItemQuantitie.BarCode = item.Custdys.BarCode;
                    ItemQuantitie.ItemStatusID = item.returnRequestDetailsStatus.StatusCode;
                    ItemQuantitie.DepartmentID = 0;
                    ItemQuantitie.TransactionID = item.ID;
                    ItemQuantitie.InsideQuantity = 1;
                    ItemQuantitie.OutsideQuantity = 0;
                    ItemQuantitie.CreatedBy = User.Identity.GetUserName();
                    ItemQuantitie.CreationDate = DateTime.Now;

                    _context.ItemsQuantities.Add(ItemQuantitie);
                    _context.SaveChanges();

                    var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.ItemID == Convert.ToInt32(item.Custdys.ItemID) && a.AttributeIds == item.Custdys.AttributeIds && a.BarCode == item.Custdys.BarCode && a.WarehouseId == item.ReturnRequestMasters.WarehouseID && a.ItemStatusID == item.returnRequestDetailsStatus.StatusCode).FirstOrDefault();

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
                        TotalQuantitie.ItemID = Convert.ToInt32(item.Custdys.ItemID);

                        TotalQuantitie.AttributeIds = item.Custdys.AttributeIds;
                        TotalQuantitie.AttributeNames = item.Custdys.AttributeNames;

                        TotalQuantitie.WarehouseId = item.ReturnRequestMasters.WarehouseID;
                        TotalQuantitie.BarCode = item.Custdys.BarCode;
                        TotalQuantitie.Quantitie = 1;
                        TotalQuantitie.ItemStatusID = item.returnRequestDetailsStatus.StatusCode;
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


                    var CustdyOld = _context.Custdys.Where(a => a.ID == item.CustdyID).FirstOrDefault();

                    CustdyOld.Active = false;
                    CustdyOld.EndDate = DateTime.Now;
                    CustdyOld.ModifiedDate = DateTime.Now;
                    CustdyOld.ModifiedBy = User.Identity.GetUserName();


                    Custdy Custdys = new Custdy();
                    Custdys.BarCodeInternal = CustdyOld.BarCodeInternal;
                    Custdys.SerialNumber = CustdyOld.SerialNumber;
                    Custdys.WarehouseID = item.ReturnRequestMasters.WarehouseID;
                    Custdys.TransactionID = item.ID;
                    Custdys.FiscalYear = DateTime.Now.Year.ToString();
                    Custdys.NationalID = User.Identity.GetUserName();
                    Custdys.DepartmentID = item.ReturnRequestMasters.STP_ST_ID;
                    Custdys.ItemID = Convert.ToInt32(item.Custdys.ItemID);
                    Custdys.AttributeIds = item.Custdys.AttributeIds;
                    Custdys.ItemStatusID = item.returnRequestDetailsStatus.StatusCode;
                    Custdys.AttributeNames = item.Custdys.AttributeNames;
                    Custdys.RequestBeneficiaryID = item.ReturnRequestMasters.RequestBeneficiaryID;
                    Custdys.Quantity = 1;
                    Custdys.BarCode = item.Custdys.BarCode;
                    Custdys.Description = item.Custdys.Description;
                    Custdys.CustdyById = 6;
                    Custdys.ItemsQuantitiesID = ItemQuantitie.ID;
                    Custdys.Active = true;
                    Custdys.StartDate = DateTime.Now;
                    Custdys.CreationDate = DateTime.Now;
                    Custdys.CreatedBy = User.Identity.GetUserName();
                    _context.Add(Custdys);

                    _context.SaveChanges();

                    item.CustdyId2 = Custdys.ID;

                    _context.SaveChanges();
                }

                return Json(true);
            }
            else
            {
                return Json(false);
            }
        }

        public JsonResult ActionDeliveryToMaintenance(int id)
        {
            var ReturnRequestMaster = _context.ReturnRequestMaster.Where(a => a.ID == id).FirstOrDefault();
            var ReturnRequestDetails = _context.ReturnRequestDetails.Where(a => a.ReturnRequestMastersID == id && a.FlagInventoryMaintenance == false && a.StatusID==3).Count();

            if (ReturnRequestDetails == 0)
            {
                ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();

                ReturnRequestMaster.MaintenanceMasterStatusId = 2;
                ReturnRequestMaster.ModifiedBy = User.Identity.GetUserName();
                ReturnRequestMaster.ModifiedDate = DateTime.Now;


                ReturnRequestMasterLogs.ReturnRequestMasterID = ReturnRequestMaster.ID;
                ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
                ReturnRequestMasterLogs.StatusID = 9;
                ReturnRequestMasterLogs.MaintenanceStatusID = 2;
                ReturnRequestMasterLogs.CreateDate = DateTime.Now;
                _context.Add(ReturnRequestMasterLogs);
                _context.SaveChanges();

                return Json(true);
            }
            else
            {
                return Json(false);
            }
        }

        public async Task<IActionResult> FormNumber3(int id)
        {

            var data = _context.ReturnRequestMaster.Include(a => a.Warehouse).FirstOrDefault(a => a.ID == id);


            ViewBag.ReturnRequestDetails = _context.ReturnRequestDetails.Include(v => v.Custdys).Include(v => v.Custdys.Item).Include(v => v.Custdys.Item.Mensuration2).Where(v => v.ReturnRequestMastersID == id).ToList();

            var ReturnRequestDetailsPrice = _context.ReturnRequestDetails.Include(v => v.Custdys).Include(v => v.Custdys.Item).Include(v => v.Custdys.Item.Mensuration2).Where(v => v.ReturnRequestMastersID == id).ToList();


            long TotalPriceForAll = 0;
            foreach (var item in ReturnRequestDetailsPrice)
            {
                TotalPriceForAll = TotalPriceForAll + item.ApproximatePrice;
            }

            data.TotalPriceForAll = StringExtensions.ConvertNumerals(TotalPriceForAll.ToString(), CultureInfo.GetCultureInfo("ar-SA"));

            var data2 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == id && a.MaintenanceStatusID == 4).FirstOrDefault();
            var data3 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == id && a.StatusID == 9 && a.MaintenanceStatusID == 0).FirstOrDefault();

            string HR_Emp_id2 = "0";
            string HR_Emp_id3 = "0";

            if (data2 is not null && data.StatusID == 9)
            {
                HR_Emp_id2 = data2.NationalID;
                ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id2).ToList();

                var TechnicalNationalId = _context.ReturnRequestDetails.Include(v => v.Custdys).Include(v => v.Custdys.Item).Include(v => v.Custdys.Item.Mensuration2).Where(v => v.ReturnRequestMastersID == id).Select(a => a.TechnicalSpecialistNationalId).FirstOrDefault();
                ViewBag.HR_Employees4 = _context.HR_Employees.Where(a => a.nationalid == TechnicalNationalId).ToList();

                if (data3 is not null)
                {
                    HR_Emp_id3 = data3.NationalID;
                    ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id3).ToList();
                }
            }
            return View(data);
        }

        public async Task<IActionResult> FormNumber9(int id)
        {

            var data = _context.ReturnRequestMaster.Include(a => a.Warehouse).FirstOrDefault(a => a.ID == id);


            var datadetails = _context.ReturnRequestDetails.Include(v => v.Custdys).Include(v => v.Custdys.Item).Include(v => v.Custdys.Item.Mensuration2).Where(v => v.ReturnRequestMastersID == id).ToList();
            ViewBag.ReturnRequestDetails = datadetails;
            data.DepartmentName = _context.STP_STVW.Where(a => a.STP_ST_ID == data.STP_ST_ID).Select(a => a.NM_A).FirstOrDefault(); 
            //var data2 = _context.WarehouseOfficial.Where(a => a.WarehouseID == data.WarehouseID && a.WarehouseOfficialTypeID == 2).FirstOrDefault();
            var data2 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == id && a.StatusID == 2).FirstOrDefault();
            var data3 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == id && a.StatusID == 9).FirstOrDefault();
            var data4 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == id && a.StatusID == 12).FirstOrDefault();
            var data5 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == id && a.StatusID == 10).FirstOrDefault();
            var data6 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == id && a.StatusID == 5).FirstOrDefault();
            //var data4 = _context.HR_Employees.Where(s => s.nationalid == data.NationalID).FirstOrDefault();

            string HR_Emp_id = "0";
            string HR_Emp_id2 = "0";
            string HR_Emp_id3 = "0";
            string HR_Emp_id4 = "0";
            string HR_Emp_id5 = "0";

            if (data2 is not null)
            {
                HR_Emp_id = data2.NationalID;
                data.SinMngWarehouse = StringExtensions.ConvertNumerals(data2.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                ViewBag.HR_Employees = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id).ToList();
            }

            if (data3 is not null && data.StatusID == 9)
            {
                HR_Emp_id2 = data3.NationalID;
                data.SinRecived = StringExtensions.ConvertNumerals(data3.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id2).ToList();
            }
            if (data4 is not null && data.StatusID != 1 && data.StatusID != 6)
            {
                HR_Emp_id3 = data4.NationalID;
                data.SinMngRequester = StringExtensions.ConvertNumerals(data4.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                ViewBag.HR_Employees3 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id3).ToList();
            }

            if (data5 is not null)
            {
                HR_Emp_id4 = data5.NationalID;
                data.SinNameCommittee = StringExtensions.ConvertNumerals(data5.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                ViewBag.HR_Employees4 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id4).ToList();
            }

            if (data6 is not null)
            {
                HR_Emp_id5 = data6.NationalID;
                data.SinAuthority = StringExtensions.ConvertNumerals(data6.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                ViewBag.HR_Employees5 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id5).ToList();
            }

            foreach (var item in datadetails)
            {               
                if (item.ReasonReturnID == 1)
                {
                    ViewBag.ReasonsReturnID1 = 1;
                } 
                else if (item.ReasonReturnID == 2 || item.ReasonReturnID == 3)
                {
                    ViewBag.ReasonsReturnID2 = 2;
                }
                else if (item.ReasonReturnID == 4 )
                {
                    ViewBag.ReasonsReturnID4 = 4;
                }
                else if (item.ReasonReturnID == 5)
                {
                    ViewBag.ReasonsReturnID5 = 5;
                }
            }

            return View(data);
        }


        public async Task<IActionResult> FormNumber10(int id, int StatusID)
        {
            string HR_Emp_id = "0";
            string HR_Emp_id2 = "0";
            string HR_Emp_id4 = "0";
            string HR_Emp_id3 = "0";
            string HR_Emp_id7 = "0";
            var data6 = _context.ReturnRequestDetails.FirstOrDefault(a => a.ID == id);
            var data = _context.ReturnRequestMaster.Include(a => a.Warehouse).FirstOrDefault(a => a.ID == data6.ReturnRequestMastersID);
            ViewBag.StatusID = StatusID;
            ViewBag.ReturnRequestDetails = _context.ReturnRequestDetails.Include(v => v.Custdys).Include(v => v.Custdys.Item).Include(v => v.Custdys.Item.Mensuration2).Where(v => v.ID == id && v.StatusID == StatusID).ToList();


            //var data2 = _context.WarehouseOfficial.Where(a => a.WarehouseID == data.WarehouseID && a.WarehouseOfficialTypeID == 4).FirstOrDefault();
            var data2 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == data.ID && a.StatusID == 2).FirstOrDefault();
            var data3 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == data.ID && a.StatusID == 9).FirstOrDefault();
            var data7 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == data.ID && a.StatusID == 5).FirstOrDefault();

            if (data2 is not null && data.StatusID == 9)
            {
                HR_Emp_id = data2.NationalID;
                ViewBag.HR_Employees = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id).ToList();
                ViewBag.HR_EmployeesSign = data2.CreateDate;
            }
            if (data3 is not null)
            {
                HR_Emp_id2 = data3.NationalID;
                ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id2).ToList();
                ViewBag.HR_EmployeesSign2 = data3.CreateDate;
            }
            if (data7 is not null && data.StatusID == 9)
            {
                HR_Emp_id7 = data7.NationalID;
                ViewBag.HR_Employees7 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id7).ToList();
                ViewBag.HR_EmployeesSign7 = data7.CreateDate;
            }

            if (StatusID == 2 || StatusID == 3)
            {
             var data5_1 = _context.ReturnToWarehouseDetails.Where(a => a.CustdyID == data6.CustdyId2 ).FirstOrDefault();
             var data4 = _context.ReturnToWarehouseLogs.Where(a => a.RequestID == data5_1.ReturnToWarehouseID && a.StatusID==2 ).FirstOrDefault();
             var data5 = _context.ReturnToWarehouseLogs.Where(a => a.RequestID == data5_1.ReturnToWarehouseID && a.StatusID == 3).FirstOrDefault();

                if (data4 is not null)
                {
                    HR_Emp_id3 = data4.NationalID;
                    var dataName3 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id3).FirstOrDefault();
                    ViewBag.HR_Employees3 = dataName3.name;
                    ViewBag.HR_EmployeesSign3 = data4.CreationDate;
                }

                if (data5 is not null)
                {
                    HR_Emp_id4 = data5.NationalID;
                    var dataName4 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id4).FirstOrDefault();
                   ViewBag.HR_Employees4 =dataName4.name;
                    ViewBag.HR_EmployeesSign4 = data5.CreationDate;
                }
            }
            else if (StatusID == 4)
            {

                var data5_1 = _context.SellReferenceDetailss.Where(a => a.CustdyId == data6.CustdyId2).FirstOrDefault();
                var data4 = _context.SellOrGiftMasters.Where(a => a.Id == data5_1.SellReferenceItemsMasterID && a.SellOrGiftMasterStatusId == 2).FirstOrDefault();
              

                if (data4 is not null)
                {
                  
                    ViewBag.HR_Employees3 = data4.PlaceName;
                    ViewBag.HR_EmployeesSign3 = data4.CreationDate;
                    ViewBag.HR_Employees4 =data4.DelegateName;
                    ViewBag.HR_EmployeesSign4 = data4.CreationDate;
                }

              
            }
            else  
            {

               
                var data4 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == data.ID && a.StatusID == 2).FirstOrDefault();
                var data5 = _context.ReturnRequestMasterLogs.Where(a => a.ReturnRequestMasterID == data.ID && a.StatusID == 9).FirstOrDefault();

                if (data4 is not null)
                {
                    HR_Emp_id3 = data4.NationalID;
                   var dataName3 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id3).FirstOrDefault();
                    ViewBag.HR_Employees3 = dataName3.name;
                    ViewBag.HR_EmployeesSign3 = data4.CreateDate;
                  
                  
                }

                if (data5 is not null)
                {
                    HR_Emp_id4 = data5.NationalID;
                   var dataName4 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id4).FirstOrDefault();
                    ViewBag.HR_Employees4 = dataName4.name;
                    ViewBag.HR_EmployeesSign4 = data5.CreateDate;
                }
            }

            return View(data);
        }

        public async Task<IActionResult> GetWarehouseID(int id)
        {
            var data = _context.ReturnRequestMaster.Where(x => x.ID == id).FirstOrDefault();
            return Json(data);

        }
        public JsonResult GetEmployeeInfo2(int id)
        {
            var data = _context.ReturnRequestMaster.Where(x => x.ID == id).FirstOrDefault();
            string UserName = data.NationalID;
            var Data = _context.HR_Employees.Where(a => a.nationalid == UserName);

            return Json(Data);
        }

        public IActionResult SelectedReturnList(int BeneficiaryId, int ItemsGroupID, int currentDepartment2)
        {
            if (BeneficiaryId == 1)
            {
                var data = _context.Custdys.Include(a => a.Item).Where(x => x.NationalID == User.Identity.GetUserName() && x.FlagReturn == 1 && x.RequestBeneficiaryID == 1 && x.Item.GroupId == ItemsGroupID && x.Active == true).ToList();
                foreach (var item in data)
                {
                    var data2 = _context.ReasonsReturn.Where(a => a.ID == item.ReasonsReturnID).FirstOrDefault();
                    item.ReasonsReturnName = data2.Name;
                }
                return View(data);
            }
            else
            {
                // var data2 = _context.HR_Employees.Where(x => x.nationalid == User.Identity.GetUserName()).FirstOrDefault();
                var data = _context.Custdys.Include(a => a.Item).Where(x => x.DepartmentID == currentDepartment2 && x.FlagReturn == 1 && x.RequestBeneficiaryID == 2 && x.Item.GroupId == ItemsGroupID && x.Active == true).ToList();
                foreach (var item in data)
                {
                    var data3 = _context.ReasonsReturn.Where(a => a.ID == item.ReasonsReturnID).FirstOrDefault();
                    item.ReasonsReturnName = data3.Name;
                }
                return View(data);
            }
        }

        public IActionResult SelectedReturnFromCustdyList(int RequestBeneficiaryId, int ItemsGroupID, int ItemID, int currentDepartment2)
        {
            if (RequestBeneficiaryId == 1)
            {
                if (ItemID == 0)
                {
                    var data = _context.Custdys.Include(a => a.Item).Where(x => x.NationalID == User.Identity.GetUserName() && x.FlagTransfer == 0 && x.FlagReturn == 0 && x.RequestBeneficiaryID == 1 && x.Item.GroupId == ItemsGroupID && x.Active == true).ToList();
                    return View(data);
                }
                else
                {
                    var data = _context.Custdys.Include(a => a.Item).Where(x => x.NationalID == User.Identity.GetUserName() && x.FlagTransfer == 0 && x.FlagReturn == 0 && x.RequestBeneficiaryID == 1 && x.Item.GroupId == ItemsGroupID && x.Active == true && x.ItemID == ItemID).ToList();
                    return View(data);
                }
            }
            else
            {
                // var data2 = _context.HR_Employees.Where(x => x.nationalid == User.Identity.GetUserName()).FirstOrDefault();
                if (ItemID == 0)
                {
                    var data = _context.Custdys.Include(a => a.Item).Where(x => x.DepartmentID == currentDepartment2 && x.FlagReturn == 0 && x.RequestBeneficiaryID == 2 && x.Item.GroupId == ItemsGroupID && x.Active == true).ToList();
                    return View(data);
                }
                else
                {
                    var data = _context.Custdys.Include(a => a.Item).Where(x => x.DepartmentID == currentDepartment2 && x.FlagReturn == 0 && x.RequestBeneficiaryID == 2 && x.Item.GroupId == ItemsGroupID && x.Active == true && x.ItemID == ItemID).ToList();
                    return View(data);
                }

            }
        }

        public async Task<IActionResult> MyRequestItemsReturnDetails(int id)
        {
            var data = await _context.ReturnRequestDetails.Where(x => x.ReturnRequestMastersID == id).Include(t => t.ReturnRequestMasters).Include(t => t.reasonsReturn).Include(t => t.returnRequestDetailsStatus).Include(t => t.Custdys).Include(t => t.Custdys.Item).ToListAsync();
            return View(data);
        }


        // GET: Stock/ReturnRequestMasters
        public async Task<IActionResult> Index()
        {
            var stocksDbContext = _context.ReturnRequestMaster.Include(r => r.RequestBeneficiarys).Include(r => r.returnRequestMasterStatus);
            return View(await stocksDbContext.ToListAsync());
        }

        // GET: Stock/ReturnRequestMasters/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var returnRequestMaster = await _context.ReturnRequestMaster
                .Include(r => r.RequestBeneficiarys)
                .Include(r => r.returnRequestMasterStatus)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (returnRequestMaster == null)
            {
                return NotFound();
            }

            return View(returnRequestMaster);
        }



        // POST: Stock/ReturnRequestMasters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReturnRequestMaster returnRequestMaster)
        {
            returnRequestMaster.NationalID = User.Identity.GetUserName();
            //var Data = _context.HR_Employees.Where(a => a.nationalid == returnRequestMaster.NationalID).FirstOrDefault();
            var Data = _context.STP_STVW.Where(a => a.STP_ST_ID == returnRequestMaster.STP_ST_ID).FirstOrDefault();
            returnRequestMaster.STP_ST_ID = Data.STP_ST_ID;
            returnRequestMaster.DepartmentIDLVL1 = Convert.ToInt32(Data.LVL);
            returnRequestMaster.CreationDate = DateTime.Now;
            returnRequestMaster.CreatedBy = User.Identity.GetUserName();
            returnRequestMaster.StatusID = 1;
            returnRequestMaster.MaintenanceMasterStatusId = 1;
            _context.Add(returnRequestMaster);
            await _context.SaveChangesAsync();

            ReturnRequestMasterLog ReturnRequestMasterLogs = new ReturnRequestMasterLog();
            ReturnRequestMasterLogs.ReturnRequestMasterID = returnRequestMaster.ID;
            ReturnRequestMasterLogs.MaintenanceStatusID = 0;
            ReturnRequestMasterLogs.NationalID = User.Identity.GetUserName();
            ReturnRequestMasterLogs.StatusID = 1;
            ReturnRequestMasterLogs.CreateDate = DateTime.Now;
            _context.Add(ReturnRequestMasterLogs);
            await _context.SaveChangesAsync();

            var Custdy = _context.Custdys.Where(a => a.Item.GroupId == returnRequestMaster.ItemsGroupID && a.RequestBeneficiaryID == returnRequestMaster.RequestBeneficiaryID && a.FlagReturn == 1 && a.NationalID == User.Identity.GetUserName()).ToList();
            if (returnRequestMaster.RequestBeneficiaryID == 2)
            {
                // var HR_Employee = _context.HR_Employees.Where(x => x.nationalid == User.Identity.GetUserName()).FirstOrDefault();
                Custdy = _context.Custdys.Where(x => x.Item.GroupId == returnRequestMaster.ItemsGroupID && x.DepartmentID == Data.STP_ST_ID && x.FlagReturn == 1 && x.RequestBeneficiaryID == returnRequestMaster.RequestBeneficiaryID).ToList();
            }
            foreach (var item in Custdy)
            {
                ReturnRequestDetails ReturnRequestDetail = new ReturnRequestDetails();
                ReturnRequestDetail.ReturnRequestMastersID = returnRequestMaster.ID;
                ReturnRequestDetail.CustdyID = item.ID;
                ReturnRequestDetail.FlagInventoryMaintenance = false;
                ReturnRequestDetail.FlagTechnicalSpecialist = false;
                ReturnRequestDetail.ReasonReturnID = item.ReasonsReturnID;
                ReturnRequestDetail.StatusID = 1;
                ReturnRequestDetail.MaintenanceDetailsStatusId = 1;
                ReturnRequestDetail.CreationDate = DateTime.Now;
                ReturnRequestDetail.CreatedBy = User.Identity.GetUserName();
                item.FlagReturn = 2;
                item.ModifiedBy = User.Identity.GetUserName();
                item.ModifiedDate = DateTime.Now;
                _context.Add(ReturnRequestDetail);
                await _context.SaveChangesAsync();

                ReturnRequestDetailsLog ReturnRequestDetailsLogs = new ReturnRequestDetailsLog();
                ReturnRequestDetailsLogs.ReturnRequestDetailsID = ReturnRequestDetail.ID;
                ReturnRequestDetailsLogs.NationalID = User.Identity.GetUserName();
                ReturnRequestDetailsLogs.StatusID = 1;
                ReturnRequestDetailsLogs.CreateDate = DateTime.Now;
                _context.Add(ReturnRequestDetailsLogs);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(MyRequestItemsReturn));
        }

        // GET: Stock/ReturnRequestMasters/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var returnRequestMaster = await _context.ReturnRequestMaster.FindAsync(id);
            if (returnRequestMaster == null)
            {
                return NotFound();
            }
            ViewData["RequestBeneficiaryID"] = new SelectList(_context.RequestBeneficiarys, "Id", "BeneficiaryName", returnRequestMaster.RequestBeneficiaryID);
            ViewData["StatusID"] = new SelectList(_context.ReturnRequestMasterStatus, "ID", "Name", returnRequestMaster.StatusID);
            return View(returnRequestMaster);
        }

        // POST: Stock/ReturnRequestMasters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,NationalID,STP_ST_ID,RequestBeneficiaryID,ReturnDateG,ReturnDateH,StatusID,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] ReturnRequestMaster returnRequestMaster)
        {
            if (id != returnRequestMaster.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(returnRequestMaster);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReturnRequestMasterExists(returnRequestMaster.ID))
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
            ViewData["RequestBeneficiaryID"] = new SelectList(_context.RequestBeneficiarys, "Id", "BeneficiaryName", returnRequestMaster.RequestBeneficiaryID);
            ViewData["StatusID"] = new SelectList(_context.ReturnRequestMasterStatus, "ID", "Name", returnRequestMaster.StatusID);
            return View(returnRequestMaster);
        }

        // GET: Stock/ReturnRequestMasters/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var returnRequestMaster = await _context.ReturnRequestMaster
                .Include(r => r.RequestBeneficiarys)
                .Include(r => r.returnRequestMasterStatus)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (returnRequestMaster == null)
            {
                return NotFound();
            }

            return View(returnRequestMaster);
        }

        // POST: Stock/ReturnRequestMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var returnRequestMaster = await _context.ReturnRequestMaster.FindAsync(id);
            _context.ReturnRequestMaster.Remove(returnRequestMaster);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReturnRequestMasterExists(int id)
        {
            return _context.ReturnRequestMaster.Any(e => e.ID == id);
        }
    }
}
