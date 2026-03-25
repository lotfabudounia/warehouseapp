using EmployeeInfo.Models;
using Main.Services.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PgdPlatformSystems.Data;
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
    [Authorize]
    public class InventoryMastersController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;

        public InventoryMastersController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService)
        {
            _httpContextAccessor = httpContextAccessor;
            _stockService = stockService;
            _context = context;
        }

        // GET: Stock/InventoryMasters
        public async Task<IActionResult> Index()
        {
            var stocksDbContext = _context.InventoryMaster.Include(i => i.InventoryMasterStatus).Include(i => i.InventoryMasterType).Include(i => i.Warehouses);
            return View(await stocksDbContext.ToListAsync());
        }

        //[ClaimRequirement(ClaimTypes.Role, "Inventory.AddNew")]
        public IActionResult InventoryMastersRequests()
        {
            int Page = 1;
            ViewBag.Page = Page;
            ViewData["InventoryTypeId"] = new SelectList(_context.InventoryMasterType, "ID", "Name");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Inventory.Inventory")]
        public IActionResult StartInventory()
        {
            int Page = 1;
            ViewBag.Page = Page;
            ViewData["InventoryTypeId"] = new SelectList(_context.InventoryMasterType, "ID", "Name");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Inventory.Inventory")]
        public IActionResult CommitteeAction()
        {
            int Page = 1;
            ViewBag.Page = Page;
            ViewData["InventoryTypeId"] = new SelectList(_context.InventoryMasterType, "ID", "Name");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            return View();
        }

        // [ClaimRequirement(ClaimTypes.Role, "Inventory.AddNew")]
        public IActionResult InventoryDone()
        {
            int Page = 1;
            ViewBag.Page = Page;
            ViewData["InventoryTypeId"] = new SelectList(_context.InventoryMasterType, "ID", "Name");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            return View();
        }
        public async Task<IActionResult> FormNumber11(int id)
        {
            try
            {
                var data2 = _context.InventoryMaster.Include(a => a.Warehouses).Where(a => a.ID == id).FirstOrDefault();
               
                var InventoryMasterLog = _context.InventoryMasterLogs.Where(a => a.InventoryMasterID == id && a.InventoryMasterStatusID == 4).FirstOrDefault();

                data2.InventoryDate = StringExtensions.ConvertNumerals(data2.InventoryDateG.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));
                data2.InventoryEndDate = StringExtensions.ConvertNumerals(InventoryMasterLog.CreateDate.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA"));

                ViewBag.InventoryDetails = _context.InventoryDetails.Include(a => a.Items.Mensuration).Include(a => a.Items).Include(a => a.Items).Where(a => a.InventoryMaster.ID == id && a.InventoryMaster.InventoryMasterStatusId == 4).ToList();

                foreach (var item in ViewBag.InventoryDetails)
                {
                    item.TotalItemsCountAR = StringExtensions.ConvertNumerals(item.TotalItemsCount.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
                    item.TotalInventoryItemsCountAR = StringExtensions.ConvertNumerals(item.TotalInventoryItemsCount.ToString(), CultureInfo.GetCultureInfo("ar-SA"));

                    item.RemainingItemsCount = item.TotalInventoryItemsCount - item.TotalItemsCount;

                    if (item.RemainingItemsCount < 0)
                    {
                        item.RemainingItemsCountARM = StringExtensions.ConvertNumerals(item.RemainingItemsCount.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
                        item.RemainingItemsCountARP = StringExtensions.ConvertNumerals("0", CultureInfo.GetCultureInfo("ar-SA"));
                    }
                    else
                    {
                        item.RemainingItemsCountARM = StringExtensions.ConvertNumerals("0", CultureInfo.GetCultureInfo("ar-SA"));
                        item.RemainingItemsCountARP = StringExtensions.ConvertNumerals(item.RemainingItemsCount.ToString(), CultureInfo.GetCultureInfo("ar-SA"));
                    }
                }

                var data3 = _context.WarehouseOfficial.Where(a => a.WarehouseID == data2.WarehouseId && a.WarehouseOfficialTypeID == 4).FirstOrDefault();
                var data4 = _context.WarehouseOfficial.Where(a => a.WarehouseID == data2.WarehouseId && a.WarehouseOfficialTypeID == 5).FirstOrDefault();
                string HR_Emp_id = "0";
                string HR_Emp_id2 = "0";

                if (data3 is not null)
                {
                    HR_Emp_id = data3.HR_EMP_ID;
                    ViewBag.HR_Employees = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id).ToList();
                }
                if (data4 is not null)
                {
                    HR_Emp_id2 = data4.HR_EMP_ID;
                    ViewBag.HR_Employees2 = _context.HR_Employees.Where(a => a.nationalid == HR_Emp_id2).ToList();
                }

                var data5 = _context.InventoryCommittee.Where(a => a.InventoryMasterId == id).ToList();
               
                if (data5 != null && data5.Any())
                {
                    int index = 1;

                    foreach (var item in data5.Take(4))
                    {
                        var empId = item.NationalID;

                        var emp = _context.HR_Employees
                            .Where(a => a.nationalid == empId)
                            .ToList();

                        // ✅ جلب تاريخ التوقيع
                        var log = _context.InventoryCommitteeLogs
                            .Where(a => a.InventoryCommitteeID == item.ID )
                            .OrderByDescending(a => a.CreateDate)
                            .FirstOrDefault();

                        string signDate = "";

                        if (log != null)
                        {
                            signDate = StringExtensions.ConvertNumerals(
                                log.CreateDate.ToString("yyyy/MM/dd"),
                                CultureInfo.GetCultureInfo("ar-SA")
                            );
                        }

                        // تخزين في ViewBag بشكل ديناميكي
                      
                        if (index == 1)
                        {
                            ViewBag.Committee1 = emp;
                            ViewBag.Committee1SignDate = signDate;
                        }                           
                        else if (index == 2)
                        {
                            ViewBag.Committee2 = emp;
                            ViewBag.Committee2SignDate = signDate;
                        }
                        else if (index == 3)
                        {
                            ViewBag.Committee3 = emp;
                            ViewBag.Committee3SignDate = signDate;
                        }
                        else if (index == 4)
                        {
                            ViewBag.Committee4 = emp;
                            ViewBag.Committee4SignDate = signDate;
                        }
                     index++;
                    }
                }

                return View(data2);
            }
            catch
            {

            }
            return View();
        }

        // GET: Stock/InventoryMasters/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inventoryMaster = await _context.InventoryMaster
                .Include(i => i.InventoryMasterStatus)
                .Include(i => i.InventoryMasterType)
                .Include(i => i.Warehouses)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (inventoryMaster == null)
            {
                return NotFound();
            }

            return View(inventoryMaster);
        }

        public async Task<IActionResult> Conferm(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inventoryMaster = await _context.InventoryMaster.Include(a => a.Warehouses).Include(a => a.InventoryMasterType).Include(a => a.InventoryMasterStatus).Where(a => a.ID == id).FirstOrDefaultAsync();

            inventoryMaster.InventoryDate = inventoryMaster.InventoryDateG.ToString("yyyy/MM/dd");
            if (inventoryMaster == null)
            {
                return NotFound();
            }

            var InventoryDetailsCount = _context.InventoryDetails.Include(a => a.InventoryMaster).Include(a => a.Items).Where(x => x.InventoryMasterId == id).Count();
            var Warehouse = _context.Warehouse.Where(x => x.WarehouseID == inventoryMaster.WarehouseId).FirstOrDefault();
      
            if (InventoryDetailsCount == 0 && inventoryMaster.InventoryTypeId == 1)
            {
                var Items = _context.Item.Where(x => x.IsActive && _context.ItemsGroup.Where(g => g.SupplyDepartmentID == Warehouse.SupplyDepartmentID).Select(g => g.Id).Contains(x.GroupId)).ToList();

                foreach (var Item in Items)
                {
                    InventoryDetails inventoryDetails = new InventoryDetails();
                    inventoryDetails.InventoryMasterId = id;
                    inventoryDetails.FlagAllAttributes = true;
                    inventoryDetails.ItemsId = Item.ItemID;
                    inventoryDetails.CreationDate = DateTime.Now;
                    inventoryDetails.CreatedBy = inventoryMaster.CreatedBy;
                    _context.Add(inventoryDetails);
                    await _context.SaveChangesAsync();
                }
            }

            return View(inventoryMaster);
        }

        public async Task<IActionResult> CommitteeActionConferm(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var inventoryMaster = await _context.InventoryMaster.Include(a => a.Warehouses).Include(a => a.InventoryMasterType).FindAsync(id); 
            var inventoryMaster = await _context.InventoryMaster.Include(a => a.Warehouses).Include(a => a.InventoryMasterType).Include(a => a.InventoryMasterStatus).Where(a => a.ID == id).FirstOrDefaultAsync();

            inventoryMaster.InventoryDate = inventoryMaster.InventoryDateG.ToString("yyyy/MM/dd");
            if (inventoryMaster == null)
            {
                return NotFound();
            }

            return View(inventoryMaster);
        }


        public async Task<IActionResult> ConfermItemsList(int ID)
        {
            var data = await _context.InventoryDetails.Include(a => a.InventoryMaster).Include(a => a.Items).Where(x => x.InventoryMasterId == ID).ToListAsync();

            return View(data);
        }

        public IActionResult InventoryMastersRequestsList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(x => x.ID == Convert.ToInt32(searchval.Trim())).Count();
                var data = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(x => x.ID == Convert.ToInt32(searchval.Trim())).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Count();
                var data = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
        }

        public IActionResult StartInventoryList(int Pages, int Takes, int searchText, string searchval)
        {
            int[] InventoryMasterIds = _context.InventoryCommittee.Where(a => a.NationalID == User.Identity.GetUserName()).Select(a => a.InventoryMasterId).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.InventoryMasterStatusId == 1 && InventoryMasterIds.Contains(x.ID)).Count();
                var data = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.InventoryMasterStatusId == 1 && InventoryMasterIds.Contains(x.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(t => t.InventoryMasterStatusId == 1 && InventoryMasterIds.Contains(t.ID)).Count();
                var data = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(t => t.InventoryMasterStatusId == 1 && InventoryMasterIds.Contains(t.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
        }
        public IActionResult CommitteeActionList(int Pages, int Takes, int searchText, string searchval)
        {
            int[] InventoryMasterIds = _context.InventoryCommittee.Where(a => a.NationalID == User.Identity.GetUserName() && a.InventoryCommitteeStatusId == 1).Select(a => a.InventoryMasterId).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.InventoryMasterStatusId == 2 && InventoryMasterIds.Contains(x.ID)).Count();
                var data = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.InventoryMasterStatusId == 2 && InventoryMasterIds.Contains(x.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(t => t.InventoryMasterStatusId == 2 && InventoryMasterIds.Contains(t.ID)).Count();
                var data = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(t => t.InventoryMasterStatusId == 2 && InventoryMasterIds.Contains(t.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
        }


        public IActionResult InventoryDoneList(int Pages, int Takes, int searchText, string searchval)
        {
            int[] InventoryMasterIds = _context.InventoryCommittee.Where(a => a.NationalID == User.Identity.GetUserName() && a.InventoryCommitteeStatusId == 2).Select(a => a.InventoryMasterId).ToArray();

            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.InventoryMasterStatusId == 4 && InventoryMasterIds.Contains(x.ID)).Count();
                var data = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.InventoryMasterStatusId == 4 && InventoryMasterIds.Contains(x.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(t => t.InventoryMasterStatusId == 4 && InventoryMasterIds.Contains(t.ID)).Count();
                var data = _context.InventoryMaster.Include(t => t.Warehouses).Include(t => t.InventoryMasterStatus).Include(t => t.InventoryMasterType).Where(t => t.InventoryMasterStatusId == 4 && InventoryMasterIds.Contains(t.ID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToList();
                return View(data);
            }
        }

        public async Task<IActionResult> InventoryMasterData(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var InventoryMaster = await _context.InventoryMaster
                .Include(m => m.InventoryMasterStatus)
                .Include(m => m.InventoryMasterType)
                .Include(m => m.Warehouses)
                .FirstOrDefaultAsync(m => m.ID == id);
            InventoryMaster.InventoryDate = InventoryMaster.InventoryDateG.ToString("yyyy/MM/dd");
            if (InventoryMaster == null)
            {
                return NotFound();
            }

            return Json(new { inventoryMaster = InventoryMaster });
        }

        public async Task<IActionResult> InventoryDetailsList(int id)
        {
            var data = await _context.InventoryDetails.Where(x => x.InventoryMasterId == id).Include(t => t.Items).Include(t => t.Items.ItemsGroup).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> InventoryCommitteeList(int id)
        {
            var data = await _context.InventoryCommittee.Where(x => x.InventoryMasterId == id).Include(t => t.InventoryCommitteeStatus).ToListAsync();

            foreach (var item2 in data)
            {
                try
                {
                    item2.EmpName = _context.HR_Employees.Where(a => a.nationalid == item2.NationalID).Select(i => i.name).FirstOrDefault();
                    item2.LevelName = _context.HR_Employees.Where(a => a.nationalid == item2.NationalID).Select(i => i.hrgrdname).FirstOrDefault();
                }
                catch (Exception e)
                {
                }

            }

            return View(data);
        }

        public JsonResult AddQuant(int DetailsID, int Quant)
        {
            var InventoryDetail = _context.InventoryDetails.Include(a => a.InventoryMaster).Where(a => a.ID == DetailsID).FirstOrDefault();
            var TotalCountItem = 0;

            if (InventoryDetail.FlagAllAttributes == true)
            {
                TotalCountItem = _context.Custdys.Where(a => a.WarehouseID == InventoryDetail.InventoryMaster.WarehouseId && a.ItemID == InventoryDetail.ItemsId && a.Active == true).Count();
            }
            else
            {
                TotalCountItem = _context.Custdys.Where(a => a.WarehouseID == InventoryDetail.InventoryMaster.WarehouseId && a.ItemID == InventoryDetail.ItemsId && a.AttributeIds == InventoryDetail.AttributeIds && a.Active == true).Count();
            }
            InventoryDetail.TotalInventoryItemsCount = Quant;
            InventoryDetail.FlagInventory = true;
            InventoryDetail.TotalItemsCount = TotalCountItem;
            InventoryDetail.RemainingItemsCount = Quant - TotalCountItem;


            _context.SaveChanges();

            return Json(new { success = 1 });
        }


        public JsonResult ApprovCommit(int id)
        {

            var success = 1;
            var inventoryCommittee = _context.InventoryCommittee.Where(a => a.InventoryMasterId == id && a.NationalID == User.Identity.GetUserName()).FirstOrDefault();

            inventoryCommittee.InventoryCommitteeStatusId = 2;
            _context.SaveChanges();

            var inventoryCommitteeCount = _context.InventoryCommittee.Where(a => a.InventoryMasterId == id && a.InventoryCommitteeStatusId == 1).Count();

            var InventoryDetail = _context.InventoryDetails.Where(a => a.InventoryMasterId == id).ToList();


            if (inventoryCommitteeCount == 0)
            {
                var inventoryMaster = _context.InventoryMaster.Where(a => a.ID == id).FirstOrDefault();

                inventoryMaster.InventoryMasterStatusId = 4;

                InventoryMasterLogs InventoryMasterLog = new InventoryMasterLogs();
                InventoryMasterLog.InventoryMasterID = id;
                InventoryMasterLog.InventoryMasterStatusID = 4;
                InventoryMasterLog.NationalID = User.Identity.GetUserName();
                InventoryMasterLog.CreateDate = DateTime.Now;
                _context.Add(InventoryMasterLog);
                _context.SaveChanges();

                success = 2;
            }

            return Json(new { success });
        }

        public JsonResult ActionToDelivery(int id)
        {

            var InventoryDetailRemaining = _context.InventoryDetails.Include(a => a.InventoryMaster).Where(a => a.InventoryMasterId == id && a.FlagInventory == false).ToList();

            foreach (var item in InventoryDetailRemaining)
            {
                var TotalCountItem = 0;
                if (item.FlagAllAttributes == true)
                {
                    TotalCountItem = _context.Custdys.Where(a => a.WarehouseID == item.InventoryMaster.WarehouseId && a.ItemID == item.ItemsId && a.Active == true).Count();
                }
                else
                {
                    TotalCountItem = _context.Custdys.Where(a => a.WarehouseID == item.InventoryMaster.WarehouseId && a.ItemID == item.ItemsId && a.AttributeIds == item.AttributeIds && a.Active == true).Count();
                }
                if (TotalCountItem == 0)
                {
                    item.TotalInventoryItemsCount = 0;
                    item.FlagInventory = true;
                    item.TotalItemsCount = TotalCountItem;
                    item.RemainingItemsCount = 0;
                    _context.SaveChanges();
                }
            }

            var InventoryDetailCount = _context.InventoryDetails.Where(a => a.InventoryMasterId == id && a.FlagInventory == false).Count();

            if (InventoryDetailCount > 0)
            {
                return Json(new { success = 2 });
            }
            else
            {
                var inventoryMaster = _context.InventoryMaster.Where(a => a.ID == id).FirstOrDefault();
                var InventoryDetail = _context.InventoryDetails.Where(a => a.InventoryMasterId == id).ToList();

                inventoryMaster.InventoryMasterStatusId = 2;

                InventoryMasterLogs InventoryMasterLog = new InventoryMasterLogs();
                InventoryMasterLog.InventoryMasterID = id;
                InventoryMasterLog.InventoryMasterStatusID = 2;
                InventoryMasterLog.NationalID = User.Identity.GetUserName();
                InventoryMasterLog.CreateDate = DateTime.Now;
                _context.Add(InventoryMasterLog);
                _context.SaveChanges();

                return Json(new { success = 1 });
            }
        }

        public JsonResult GetWarehouse(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.Warehouse.Where(y => y.Stp_ST_ID == Id && y.WarehouseNatureID != 3 && y.Mechanisms == false).Select(c => new
            {
                ID = c.WarehouseID,
                Text = c.WarehouseName
            });


            return Json(ranks);

        }
        // GET: Stock/InventoryMasters/Create
        // [ClaimRequirement(ClaimTypes.Role, "Inventory.AddNew")]
        public IActionResult Create()
        {
             //ViewData["RegionID"] = new SelectList(_context.Region, "Id", "Name");
            ViewData["RegionID"] = new SelectList(_context.STP_STVW.Where(a => a.PRNT_ST_ID == 12928 && a.VSBL == true && a.HR_MJR_ST_ID != 25 && a.HR_MJR_ST_ID !=-1), "STP_ST_ID", "NM_A");
            ViewData["InventoryTypeId"] = new SelectList(_context.InventoryMasterType, "ID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            ViewData["ItemId"] = new SelectList(_context.Item.OrderBy(a => a.Name), "ItemID", "Name");
            ViewData["ItemDescriptionId"] = new SelectList(_context.ItemDescriptions, "ID", "Description");
            return View();
        }

        // POST: Stock/InventoryMasters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InventoryMaster inventoryMaster)
        {

            inventoryMaster.InventoryDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(inventoryMaster.InventoryDateH));
            inventoryMaster.CreationDate = DateTime.Now;
            inventoryMaster.CreatedBy = User.Identity.GetUserName();
            inventoryMaster.InventoryMasterStatusId = 1;
            _context.Add(inventoryMaster);

            await _context.SaveChangesAsync();

            InventoryMasterLogs inventoryMasterLogs = new InventoryMasterLogs();
            inventoryMasterLogs.InventoryMasterID = inventoryMaster.ID;
            inventoryMasterLogs.InventoryMasterStatusID = 1;
            inventoryMasterLogs.CreateDate = DateTime.Now;
            inventoryMasterLogs.NationalID = User.Identity.GetUserName();
            _context.Add(inventoryMasterLogs);

            await _context.SaveChangesAsync();
            var nvc = HttpContext.Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString());

            foreach (var item in nvc)
            {
                int count = item.Key.Length;
                if (count > 9)
                {
                    string Key = item.Key.Substring(0, 8);
                    if (Key == "tblValue")
                    {
                        InventoryDetails inventoryDetails = new InventoryDetails();
                        var lines = item.Value.Split(',');
                        long ItemsId = Convert.ToInt64(lines[3]);
                        string FlagAllAttributes = lines[4];

                        string AttributeIds;
                        string AttrebutesValuesName;

                        inventoryDetails.InventoryMasterId = inventoryMaster.ID;
                        inventoryDetails.ItemsId = ItemsId;
                        if (FlagAllAttributes == "true")
                        {
                            inventoryDetails.FlagAllAttributes = true;
                        }
                        else
                        {
                            AttributeIds = lines[5].ToString();
                            AttrebutesValuesName = lines[6].ToString();
                            inventoryDetails.FlagAllAttributes = false;
                            inventoryDetails.AttributeIds = AttributeIds;
                            inventoryDetails.AttributeNames = AttrebutesValuesName;
                        }
                        inventoryDetails.CreationDate = DateTime.Now;
                        inventoryDetails.CreatedBy = User.Identity.GetUserName();

                        _context.Add(inventoryDetails);
                        await _context.SaveChangesAsync();
                    }

                    string Key2 = item.Key.Substring(0, 9);
                    if (Key2 == "tbl2Value")
                    {
                        InventoryCommittee inventoryCommittee = new InventoryCommittee();
                        var lines = item.Value.Split(',');
                        string NationalID = lines[0].ToString();

                        inventoryCommittee.InventoryMasterId = inventoryMaster.ID;
                        inventoryCommittee.InventoryCommitteeStatusId = 1;
                        inventoryCommittee.NationalID = NationalID;
                        inventoryCommittee.CreationDate = DateTime.Now;
                        inventoryCommittee.CreatedBy = User.Identity.GetUserName();

                        _context.Add(inventoryCommittee);
                        await _context.SaveChangesAsync();

                        InventoryCommitteeLogs inventoryCommitteeLogs = new InventoryCommitteeLogs();
                        inventoryCommitteeLogs.InventoryMasterID = inventoryMaster.ID;
                        inventoryCommitteeLogs.InventoryCommitteeID = inventoryCommittee.ID;
                        inventoryCommitteeLogs.InventoryCommitteeStatusID = 1;
                        inventoryCommitteeLogs.CreateDate = DateTime.Now;
                        inventoryCommitteeLogs.NationalID = User.Identity.GetUserName();
                        _context.Add(inventoryCommitteeLogs);
                        await _context.SaveChangesAsync();

                    }
                }
            }

            return RedirectToAction(nameof(InventoryMastersRequests));
        }

        // GET: Stock/InventoryMasters/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inventoryMaster = await _context.InventoryMaster.FindAsync(id);
            if (inventoryMaster == null)
            {
                return NotFound();
            }
            ViewData["InventoryMasterStatusId"] = new SelectList(_context.InventoryMasterStatus, "ID", "Name", inventoryMaster.InventoryMasterStatusId);
            ViewData["InventoryTypeId"] = new SelectList(_context.InventoryMasterType, "ID", "Name", inventoryMaster.InventoryTypeId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", inventoryMaster.WarehouseId);
            return View(inventoryMaster);
        }

        // POST: Stock/InventoryMasters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,WarehouseId,InventoryTypeId,InventoryMasterStatusId,InventoryDateG,InventoryDateH,TotalItemsCount,TotalInventoryItemsCount,RemainingItemsCount,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] InventoryMaster inventoryMaster)
        {
            if (id != inventoryMaster.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inventoryMaster);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InventoryMasterExists(inventoryMaster.ID))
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
            ViewData["InventoryMasterStatusId"] = new SelectList(_context.InventoryMasterStatus, "ID", "Name", inventoryMaster.InventoryMasterStatusId);
            ViewData["InventoryTypeId"] = new SelectList(_context.InventoryMasterType, "ID", "Name", inventoryMaster.InventoryTypeId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", inventoryMaster.WarehouseId);
            return View(inventoryMaster);
        }

        // GET: Stock/InventoryMasters/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inventoryMaster = await _context.InventoryMaster
                .Include(i => i.InventoryMasterStatus)
                .Include(i => i.InventoryMasterType)
                .Include(i => i.Warehouses)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (inventoryMaster == null)
            {
                return NotFound();
            }

            return View(inventoryMaster);
        }

        // POST: Stock/InventoryMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inventoryMaster = await _context.InventoryMaster.FindAsync(id);
            _context.InventoryMaster.Remove(inventoryMaster);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InventoryMasterExists(int id)
        {
            return _context.InventoryMaster.Any(e => e.ID == id);
        }
    }
}
