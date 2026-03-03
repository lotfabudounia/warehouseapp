using EmployeeInfo.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PgdPlatformSystems.Models;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Main.Services.Models;


namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class ReturnToWarehousesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;

        public ReturnToWarehousesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _stockService = stockService;
        }

        // GET: Stock/ReturnToWarehouses
        public async Task<IActionResult> Index()
        {
            var stocksDbContext = _context.ReturnToWarehouse.Include(r => r.ReturnToWarehouseStatus).Include(r => r.Warehouses).Include(r => r.Warehouses2);
            return View(await stocksDbContext.ToListAsync());
        }

        public IActionResult MyReturnToWarehouses()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> MyReturnToWarehousesList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ID == Convert.ToInt32(searchval.Trim())).Count();
                var data = await _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ID == Convert.ToInt32(searchval.Trim())).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Count();
                var data = await _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }

        public IActionResult ReceiveItem()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }
        public IActionResult ReceiveItemConfirm()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> ReceiveItemListConfirm(int Pages, int Takes, int searchText, string searchval)
        {

            long[] WarehouseReturnIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 4)).Select(a => a.WarehouseID).ToArray();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.ReturnToWarehouseStatusID == 3 && WarehouseReturnIDs.Contains(x.ToWarehousesID)).Count();
                var data = await _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.ReturnToWarehouseStatusID == 3 && WarehouseReturnIDs.Contains(x.ToWarehousesID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ReturnToWarehouseStatusID == 3 && WarehouseReturnIDs.Contains(x.ToWarehousesID)).Count();
                var data = await _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ReturnToWarehouseStatusID == 3 && WarehouseReturnIDs.Contains(x.ToWarehousesID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }
     public async Task<IActionResult> ReceiveItemList(int Pages, int Takes, int searchText, string searchval)
        {

            long[] WarehouseReturnIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && (a.WarehouseOfficialTypeID == 5 || a.WarehouseOfficialTypeID == 10)).Select(a => a.WarehouseID).ToArray();


            Paging pg = new Paging(_httpContextAccessor);
            int skip = 0;
            int total = 0;
            if (searchText == 1)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.ReturnToWarehouseStatusID == 1 && WarehouseReturnIDs.Contains(x.ToWarehousesID)).Count();
                var data = await _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ID == Convert.ToInt32(searchval.Trim()) && x.ReturnToWarehouseStatusID == 1 && WarehouseReturnIDs.Contains(x.ToWarehousesID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ReturnToWarehouseStatusID == 1 && WarehouseReturnIDs.Contains(x.ToWarehousesID)).Count();
                var data = await _context.ReturnToWarehouse.Include(t => t.Warehouses).Include(t => t.Warehouses2).Include(t => t.ReturnToWarehouseStatus).Where(x => x.ReturnToWarehouseStatusID == 1 && WarehouseReturnIDs.Contains(x.ToWarehousesID)).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }

        public async Task<IActionResult> ReceiveItemDetailsList(int id)
        {
            var data = await _context.ReturnToWarehouseDetails.Where(x => x.ReturnToWarehouseID == id).Include(t => t.Custdys).Include(t => t.Custdys.Item).Include(t => t.Custdys.Item.ItemsGroup).ToListAsync();
            return View(data);
        }

        public JsonResult DeliveryToWarehouseActionByBarCode(int id, string barCode)
        {
            var data = _context.ReturnToWarehouseDetails.Where(x => x.ReturnToWarehouseID == id && x.Custdys.BarCodeInternal.Replace("/", "") == barCode.Replace("/", "") && x.FlagInventoryWarehouse == false).Include(t => t.ReturnToWarehouse).Include(t => t.Custdys.Item.ItemsGroup).Include(t => t.Custdys.Item).FirstOrDefault();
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

        public async Task<IActionResult> RequestDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ReturnToWarehouse = await _context.ReturnToWarehouse
                .Include(m => m.ReturnToWarehouseStatus)
                .Include(m => m.Warehouses)
                .Include(m => m.Warehouses2)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (ReturnToWarehouse == null)
            {
                return NotFound();
            } 

            return Json(new { returnToWarehouse = ReturnToWarehouse });
        }



        public JsonResult ActionDeliveryToWarehouse2(int id)
        {
            var ReturnToWarehouse = _context.ReturnToWarehouse.Where(a => a.ID == id).FirstOrDefault();
            var ReturnToWarehouseDetails = _context.ReturnToWarehouseDetails.Where(a => a.ReturnToWarehouseID == id && a.FlagInventoryWarehouse == false).Count();
            var WarehouseOfficials = _context.WarehouseOfficial.Where(a => a.WarehouseID == ReturnToWarehouse.ToWarehousesID && a.WarehouseOfficialTypeID == 5 && a.HR_EMP_ID == User.Identity.GetUserName()).FirstOrDefault();
          //  var WarehouseOfficialsFrom = _context.WarehouseOfficial.Where(a => a.WarehouseID == ReturnToWarehouse.FromWarehousesID && a.WarehouseOfficialTypeID == 5).FirstOrDefault();

            if (WarehouseOfficials is null )
            {
                return Json(false);
            }
            else if (ReturnToWarehouseDetails == 0)
            {
                ReturnToWarehouseLogs ReturnToWarehouseLog = new ReturnToWarehouseLogs(); 
                ReturnToWarehouse.ReturnToWarehouseStatusID = 3;
                ReturnToWarehouse.ModifiedBy = User.Identity.GetUserName();
                ReturnToWarehouse.ModifiedDate = DateTime.Now;
                ReturnToWarehouseLog.RequestID = ReturnToWarehouse.ID;
                ReturnToWarehouseLog.NationalID = User.Identity.GetUserName();
                ReturnToWarehouseLog.StatusID = 3;
                ReturnToWarehouseLog.CreationDate = DateTime.Now;
                _context.Add(ReturnToWarehouseLog);
                _context.SaveChanges();

                return Json(true);
            }
            else
            {
                return Json(false);
            }
        }
       public JsonResult ActionDeliveryToWarehouseConfirm(int id)
            {
                var ReturnToWarehouse = _context.ReturnToWarehouse.Where(a => a.ID == id).FirstOrDefault();
                var ReturnToWarehouseDetails = _context.ReturnToWarehouseDetails.Where(a => a.ReturnToWarehouseID == id && a.FlagInventoryWarehouse == false).Count();
                var WarehouseOfficials = _context.WarehouseOfficial.Where(a => a.WarehouseID == ReturnToWarehouse.ToWarehousesID && a.WarehouseOfficialTypeID == 4 && a.HR_EMP_ID == User.Identity.GetUserName()).FirstOrDefault();
                //var WarehouseOfficialsFrom = _context.WarehouseOfficial.Where(a => a.WarehouseID == ReturnToWarehouse.FromWarehousesID && a.WarehouseOfficialTypeID == 4).FirstOrDefault();

                if (WarehouseOfficials is null)
                {
                    return Json(false);
                }
                else if (ReturnToWarehouseDetails == 0)
                {
                    ReturnToWarehouseLogs ReturnToWarehouseLog = new ReturnToWarehouseLogs(); 
                    ReturnToWarehouse.ReturnToWarehouseStatusID = 2;
                    ReturnToWarehouse.ModifiedBy = User.Identity.GetUserName();
                    ReturnToWarehouse.ModifiedDate = DateTime.Now;
                    ReturnToWarehouseLog.RequestID = ReturnToWarehouse.ID;
                    ReturnToWarehouseLog.NationalID = User.Identity.GetUserName();
                    ReturnToWarehouseLog.StatusID = 2;
                    ReturnToWarehouseLog.CreationDate = DateTime.Now;
                    _context.Add(ReturnToWarehouseLog);
                    _context.SaveChanges();

                    var ReturnRequestDetailsSave = _context.ReturnToWarehouseDetails.Include(a => a.ReturnToWarehouse).Include(a => a.Custdys).Where(a => a.ReturnToWarehouseID == id && a.FlagInventoryWarehouse == true).ToList();

                    foreach (var item in ReturnRequestDetailsSave)
                    {
                        ItemQuantities ItemQuantitie = new ItemQuantities();
                        ItemQuantitie.TypeID = 3;
                        ItemQuantitie.ItemId = Convert.ToInt32(item.Custdys.ItemID);
                        ItemQuantitie.AttributeIds = item.Custdys.AttributeIds;
                        ItemQuantitie.AttributeNames = item.Custdys.AttributeNames;
                        ItemQuantitie.WarehouseID = item.ReturnToWarehouse.ToWarehousesID;
                        ItemQuantitie.NationalID = User.Identity.GetUserName();
                        ItemQuantitie.BarCode = item.Custdys.BarCode;
                        ItemQuantitie.ItemStatusID = item.Custdys.ItemStatusID;
                        ItemQuantitie.TransactionID = item.ID;
                        ItemQuantitie.InsideQuantity = 1;
                        ItemQuantitie.OutsideQuantity = 0;
                        ItemQuantitie.CreatedBy = User.Identity.GetUserName();
                        ItemQuantitie.CreationDate = DateTime.Now;
                        _context.ItemsQuantities.Add(ItemQuantitie);
                        _context.SaveChanges();

                        var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.ItemID == Convert.ToInt32(item.Custdys.ItemID) && a.AttributeIds == item.Custdys.AttributeIds && a.BarCode == item.Custdys.BarCode && a.WarehouseId == item.ReturnToWarehouse.ToWarehousesID && a.ItemStatusID == item.Custdys.ItemStatusID).FirstOrDefault();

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

                            TotalQuantitie.WarehouseId = item.ReturnToWarehouse.ToWarehousesID;
                            TotalQuantitie.BarCode = item.Custdys.BarCode;
                            TotalQuantitie.Quantitie = 1;
                            TotalQuantitie.ItemStatusID = item.Custdys.ItemStatusID;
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


                        ItemQuantities ItemQuantitieFrom = new ItemQuantities();
                        ItemQuantitieFrom.TypeID = 3;
                        ItemQuantitieFrom.ItemId = Convert.ToInt32(item.Custdys.ItemID);
                        ItemQuantitieFrom.AttributeIds = item.Custdys.AttributeIds;
                        ItemQuantitieFrom.AttributeNames = item.Custdys.AttributeNames;
                        ItemQuantitieFrom.WarehouseID = item.ReturnToWarehouse.FromWarehousesID;
                        ItemQuantitieFrom.NationalID = User.Identity.GetUserName();
                        ItemQuantitieFrom.BarCode = item.Custdys.BarCode;
                        ItemQuantitieFrom.ItemStatusID = item.Custdys.ItemStatusID;
                        ItemQuantitieFrom.TransactionID = item.ID;
                        ItemQuantitieFrom.InsideQuantity = 0;
                        ItemQuantitieFrom.OutsideQuantity = 1;
                        ItemQuantitieFrom.CreatedBy = User.Identity.GetUserName();
                        ItemQuantitieFrom.CreationDate = DateTime.Now;
                        _context.ItemsQuantities.Add(ItemQuantitieFrom);
                        _context.SaveChanges();

                        var TotalQuantitieFromOld = _context.TotalQuantitie.Where(a => a.ItemID == Convert.ToInt32(item.Custdys.ItemID) && a.AttributeIds == item.Custdys.AttributeIds && a.BarCode == item.Custdys.BarCode && a.WarehouseId == item.ReturnToWarehouse.FromWarehousesID && a.ItemStatusID == item.Custdys.ItemStatusID).FirstOrDefault();

                        if (TotalQuantitieFromOld != null)
                        {
                            TotalQuantitiesLogs TotalQuantitiesFromLog = new TotalQuantitiesLogs();
                            TotalQuantitiesFromLog.TotalQuantitiesId = TotalQuantitieFromOld.ID;
                            TotalQuantitiesFromLog.OldQuantitie = TotalQuantitieFromOld.Quantitie;
                            TotalQuantitieFromOld.Quantitie = TotalQuantitieFromOld.Quantitie - 1;
                            TotalQuantitieFromOld.LastUpdate = DateTime.Now;
                            TotalQuantitieFromOld.LastUserUpdate = User.Identity.GetUserName();
                            TotalQuantitiesFromLog.NewQuantitie = TotalQuantitieFromOld.Quantitie;
                            TotalQuantitiesFromLog.LastDateUpdate = DateTime.Now;
                            _context.Add(TotalQuantitiesFromLog);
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
                        Custdys.WarehouseID = item.ReturnToWarehouse.ToWarehousesID;
                        Custdys.TransactionID = item.ID;
                        Custdys.FiscalYear = DateTime.Now.Year.ToString();
                        Custdys.NationalID = User.Identity.GetUserName();
                        Custdys.ItemID = Convert.ToInt32(item.Custdys.ItemID);
                        Custdys.AttributeIds = item.Custdys.AttributeIds;
                        Custdys.AttributeNames = item.Custdys.AttributeNames;
                        Custdys.Quantity = 1;
                        Custdys.ItemStatusID = item.Custdys.ItemStatusID;
                        Custdys.BarCode = item.Custdys.BarCode;
                        Custdys.Description = item.Custdys.Description;
                        Custdys.CustdyById = 6;
                        Custdys.TransactionID = Custdys.ID;
                        Custdys.ItemsQuantitiesID = ItemQuantitie.ID;
                        Custdys.Active = true;
                        Custdys.StartDate = DateTime.Now;
                        Custdys.CreationDate = DateTime.Now;
                        Custdys.CreatedBy = User.Identity.GetUserName();
                        _context.Add(Custdys);
                        _context.SaveChanges();
                    }

                    return Json(true);
                }
                else
                {
                    return Json(false);
                }
            }

        public async Task<IActionResult> MyReturnToWarehousesDetailsList(int id)
        {
            var data = await _context.ReturnToWarehouseDetails.Where(x => x.ReturnToWarehouseID == id).Include(t => t.Custdys).Include(t => t.Custdys.Item).Include(t => t.Custdys.Item.ItemsGroup).ToListAsync();
            return View(data);
        }


        // GET: Stock/ReturnToWarehouses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var returnToWarehouse = await _context.ReturnToWarehouse
                .Include(r => r.ReturnToWarehouseStatus)
                .Include(r => r.Warehouses)
                .Include(r => r.Warehouses2)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (returnToWarehouse == null)
            {
                return NotFound();
            }

            return View(returnToWarehouse);
        }


        public IActionResult SelectedReturnFromCustdyList(int fromWarehousesID, bool IsReserved)
        {
            if (IsReserved == true)
            {
                var data = _context.Custdys.Include(a => a.Item).Where(x => x.Active == true && x.NationalID == User.Identity.GetUserName() && x.IsReserved == true && (x.ItemStatusID == 4 || x.ItemStatusID == 7) && x.WarehouseID == fromWarehousesID).ToList();
                
                return View(data);
            }
            else
            {
                var data = _context.Custdys.Include(a => a.Item).Where(x => x.Active == true && x.NationalID == User.Identity.GetUserName() && (x.ItemStatusID == 4 || x.ItemStatusID == 7) && x.IsReserved == false && x.WarehouseID == fromWarehousesID).ToList();
                return View(data);
            }
        }

        public JsonResult selectionItem(int Custdyid, bool IsReserved)
        {
            var CustdysSelection2 = _context.Custdys.Where(x => x.ID == Custdyid).FirstOrDefault(); 
            CustdysSelection2.IsReserved = IsReserved;
            _context.SaveChangesAsync();
            var success = 1;
            return Json(new { success });
        }

        public async Task<IActionResult> MoveToWarehouseActionConfirm(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ReturnToWarehouse = await _context.ReturnToWarehouse.FindAsync(id);
            if (ReturnToWarehouse == null)
            {
                return NotFound();
            }


            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(ReturnToWarehouse);
        }

        public async Task<IActionResult> MoveToWarehouseAction(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ReturnToWarehouse = await _context.ReturnToWarehouse.FindAsync(id);
            if (ReturnToWarehouse == null)
            {
                return NotFound();
            }


            ViewData["StatusId"] = new SelectList(_context.RequestStatusDetails.Where(x => x.Id != 1), "Id", "StatusName");
            return View(ReturnToWarehouse);
        }

        public IActionResult MoveToWarehouseActionList(int id)
        {
            var data = _context.ReturnToWarehouseDetails.Where(x => x.ReturnToWarehouseID == id).Include(t => t.ReturnToWarehouse).Include(t => t.Custdys.Item.ItemsGroup).Include(t => t.Custdys.Item).ToList();

            return View(data);
        }
public IActionResult MoveToWarehouseActionListConfirm(int id)
        {
            var data = _context.ReturnToWarehouseDetails.Where(x => x.ReturnToWarehouseID == id).Include(t => t.ReturnToWarehouse).Include(t => t.Custdys.Item.ItemsGroup).Include(t => t.Custdys.Item).ToList();

            return View(data);
        }
        // GET: Stock/ReturnToWarehouses/Create
        public IActionResult Create()
        {
            long[] WarehouseID = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName()).Select(a => a.WarehouseID).ToArray();

            ViewData["FromWarehousesID"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 4 && WarehouseID.Contains(x.WarehouseID)), "WarehouseID", "WarehouseName");
            ViewData["ToWarehousesID"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 2), "WarehouseID", "WarehouseName");
            return View();
        }

        // POST: Stock/ReturnToWarehouses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReturnToWarehouse returnToWarehouse)
        { 
            returnToWarehouse.ReturnToWarehouseStatusID = 1; 
            returnToWarehouse.CreationDate = DateTime.Now;
            returnToWarehouse.CreatedBy = User.Identity.GetUserName(); 
            _context.Add(returnToWarehouse);
            await _context.SaveChangesAsync();

            ReturnToWarehouseLogs returnToWarehouseLogs = new ReturnToWarehouseLogs();
            returnToWarehouseLogs.RequestID = returnToWarehouse.ID;
            returnToWarehouseLogs.NationalID = User.Identity.GetUserName();
            returnToWarehouseLogs.StatusID = 1;
            returnToWarehouseLogs.CreationDate = DateTime.Now;
            _context.Add(returnToWarehouseLogs);
            await _context.SaveChangesAsync();

            var Custdy = _context.Custdys.Where(a => a.WarehouseID == returnToWarehouse.FromWarehousesID && a.IsReserved == true && a.Active==true && a.NationalID == User.Identity.GetUserName()).ToList();
            

            foreach (var item in Custdy)
            {
                ReturnToWarehouseDetails ReturnToWarehouseDetail = new ReturnToWarehouseDetails();
                ReturnToWarehouseDetail.ReturnToWarehouseID = returnToWarehouse.ID;
                ReturnToWarehouseDetail.CustdyID = item.ID; 
                ReturnToWarehouseDetail.CreationDate = DateTime.Now;
                ReturnToWarehouseDetail.CreatedBy = User.Identity.GetUserName();
                item.FlagReturn = 2;
                _context.Add(ReturnToWarehouseDetail);
                await _context.SaveChangesAsync(); 
            }


            return RedirectToAction(nameof(MyReturnToWarehouses));
        }

        // GET: Stock/ReturnToWarehouses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var returnToWarehouse = await _context.ReturnToWarehouse.FindAsync(id);
            if (returnToWarehouse == null)
            {
                return NotFound();
            }
            ViewData["ReturnToWarehouseStatusID"] = new SelectList(_context.ReturnToWarehouseStatus, "ID", "Name", returnToWarehouse.ReturnToWarehouseStatusID);
            ViewData["FromWarehousesID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", returnToWarehouse.FromWarehousesID);
            ViewData["ToWarehousesID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", returnToWarehouse.ToWarehousesID);
            return View(returnToWarehouse);
        }

        // POST: Stock/ReturnToWarehouses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,FromWarehousesID,ToWarehousesID,ReturnToWarehouseStatusID,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] ReturnToWarehouse returnToWarehouse)
        {
            if (id != returnToWarehouse.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(returnToWarehouse);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReturnToWarehouseExists(returnToWarehouse.ID))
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
            ViewData["ReturnToWarehouseStatusID"] = new SelectList(_context.ReturnToWarehouseStatus, "ID", "Name", returnToWarehouse.ReturnToWarehouseStatusID);
            ViewData["FromWarehousesID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", returnToWarehouse.FromWarehousesID);
            ViewData["ToWarehousesID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", returnToWarehouse.ToWarehousesID);
            return View(returnToWarehouse);
        }

        // GET: Stock/ReturnToWarehouses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var returnToWarehouse = await _context.ReturnToWarehouse
                .Include(r => r.ReturnToWarehouseStatus)
                .Include(r => r.Warehouses)
                .Include(r => r.Warehouses2)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (returnToWarehouse == null)
            {
                return NotFound();
            }

            return View(returnToWarehouse);
        }

        // POST: Stock/ReturnToWarehouses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var returnToWarehouse = await _context.ReturnToWarehouse.FindAsync(id);
            _context.ReturnToWarehouse.Remove(returnToWarehouse);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReturnToWarehouseExists(int id)
        {
            return _context.ReturnToWarehouse.Any(e => e.ID == id);
        }
    }
}
