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
using System.Security.Claims;

namespace PgdPlatformSystems.Areas.Stock
{
    [Area("Stock")]
    public class SellOrGiftMastersController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;

        public SellOrGiftMastersController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _stockService = stockService;
        }


        public async Task<IActionResult> RequestDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var SellOrGiftMaster = await _context.SellOrGiftMasters
                .Include(m => m.SellOrGiftMasterTypes)
                .Include(m => m.SellOrGiftMasterStatuss)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (SellOrGiftMaster == null)
            {
                return NotFound();
            }

            return Json(new { SellOrGiftMaster = SellOrGiftMaster });
        }

      //  [ClaimRequirement(ClaimTypes.Role, "Return.SellReferenceMastersses")]
        public IActionResult SellOrGiftMastersOrders()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }


        public async Task<IActionResult> SellOrGiftMastersOrdersDetailsList(int id)
        {
            var data = await _context.SellReferenceDetailss.Where(x => x.SellOrGiftMasterID == id).Include(t => t.Custdys).Include(t => t.Custdys.Item).Include(t => t.Custdys.Item.ItemsGroup).ToListAsync();
            return View(data);
        }


        public async Task<IActionResult> SellOrGiftMastersOrdersList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.SellOrGiftMasters.Include(t => t.SellOrGiftMasterTypes).Include(t => t.SellOrGiftMasterStatuss).Where(x => x.Id == Convert.ToInt32(searchval.Trim())).Count();
                var data = await _context.SellOrGiftMasters.Include(t => t.SellOrGiftMasterTypes).Include(t => t.SellOrGiftMasterStatuss).Where(x => x.Id == Convert.ToInt32(searchval.Trim())).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.SellOrGiftMasters.Include(t => t.SellOrGiftMasterTypes).Include(t => t.SellOrGiftMasterStatuss).Count();
                var data = await _context.SellOrGiftMasters.Include(t => t.SellOrGiftMasterTypes).Include(t => t.SellOrGiftMasterStatuss).OrderByDescending(x => x.Id).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }

        public async Task<IActionResult> SellOrGiftMastersOrdersAction(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var SellOrGiftMaster = _context.SellOrGiftMasters.Include(a => a.SellOrGiftMasterTypes).Where(x => x.Id == id).FirstOrDefault();
            if (SellOrGiftMaster == null)
            {
                return NotFound();
            }
             
            return View(SellOrGiftMaster);
        }

        public IActionResult SellOrGiftMastersOrdersActionList(int id)
        {
            var data = _context.SellReferenceDetailss.Where(x => x.SellOrGiftMasterID == id).Include(t => t.SellReferenceDetailsStatusss).Include(t => t.Custdys.Item.ItemsGroup).Include(t => t.Custdys.Item).ToList();

            return View(data);
        }

        public JsonResult FlagInventoryByBarCode(int id, string barCode)
        {
            var data = _context.SellReferenceDetailss.Where(x => x.SellOrGiftMasterID == id && x.Custdys.BarCodeInternal.Replace("/", "") == barCode.Replace("/", "") && x.FlagInventory == 0).Include(t => t.Custdys.Item.ItemsGroup).Include(t => t.Custdys.Item).FirstOrDefault();
            var success = 1;
            if (data is null)
            {
                success = 2;
            }
            else
            {
                data.FlagInventory = 1;
                _context.SaveChangesAsync();
            }

            return Json(new { success });
        }

        public JsonResult CheckActiveCode(int id,string ActiveCode)
        {
            var SellOrGiftMaster = _context.SellOrGiftMasters.Where(a => a.Id == id && a.Code == ActiveCode).Count(); 
            if (SellOrGiftMaster == 0)
            { 
                return Json(false);
            }
            else
            {
                return Json(true);
            }
        }

        public JsonResult ActionSellOrGiftDone(int id)
        {
            var SellOrGiftMaster = _context.SellOrGiftMasters.Where(a => a.Id == id).FirstOrDefault();
            var SellReferenceDetails = _context.SellReferenceDetailss.Where(a => a.SellOrGiftMasterID == id && a.FlagInventory == 0).Count();
             

            if (SellReferenceDetails == 0)
            {
                int ItemStatusId = 0;
                if (SellOrGiftMaster.SellOrGiftMasterTypeId == 1)
                {
                    ItemStatusId = 10;
                }
                else
                {
                    ItemStatusId = 9;
                }


                SellOrGiftMaster.SellOrGiftMasterStatusId = 2;
                SellOrGiftMaster.ModifiedBy = User.Identity.GetUserName();
                SellOrGiftMaster.ModifiedDate = DateTime.Now;

                var SellReferenceDetailsDone = _context.SellReferenceDetailss.Include(x => x.Custdys).Where(x => x.SellOrGiftMasterID == id && x.FlagInventory == 1).ToList();


                foreach (var item in SellReferenceDetailsDone)
                {

                    var SellReferenceMastersToGetWarehouse = _context.SellReferenceMasterss.Where(x => x.ID == item.SellReferenceItemsMasterID).FirstOrDefault();

                    ItemQuantities ItemQuantitie = new ItemQuantities();
                    ItemQuantitie.TypeID = 2;
                    ItemQuantitie.ItemId = Convert.ToInt32(item.Custdys.ItemID);
                    ItemQuantitie.AttributeIds = item.Custdys.AttributeIds;
                    ItemQuantitie.AttributeNames = item.Custdys.AttributeNames;
                    ItemQuantitie.WarehouseID = SellReferenceMastersToGetWarehouse.FromWarehousesID;
                    ItemQuantitie.NationalID = "0";
                    ItemQuantitie.BarCode = item.Custdys.BarCode;
                    ItemQuantitie.ItemStatusID = 5;
                    ItemQuantitie.DepartmentID = 0;
                    ItemQuantitie.TransactionID = Convert.ToInt32(item.SellOrGiftMasterID);
                    ItemQuantitie.InsideQuantity = 0;
                    ItemQuantitie.OutsideQuantity = 1;
                    ItemQuantitie.CreatedBy = User.Identity.GetUserName();
                    ItemQuantitie.CreationDate = DateTime.Now;

                    _context.ItemsQuantities.Add(ItemQuantitie);
                    _context.SaveChanges();

                    var TotalQuantitieOld = _context.TotalQuantitie.Where(a => a.ItemID == Convert.ToInt32(item.Custdys.ItemID) && a.AttributeIds == item.Custdys.AttributeIds && a.BarCode == item.Custdys.BarCode && a.WarehouseId == SellReferenceMastersToGetWarehouse.FromWarehousesID && a.ItemStatusID == 5).FirstOrDefault();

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
                        _context.SaveChanges();
                    }

                    var CustdyOld = _context.Custdys.Where(a => a.ID == item.CustdyId).FirstOrDefault();

                    CustdyOld.Active = false;
                    CustdyOld.EndDate = DateTime.Now;
                    CustdyOld.ModifiedDate = DateTime.Now;
                    CustdyOld.ItemStatusID = ItemStatusId;
                    CustdyOld.ModifiedBy = User.Identity.GetUserName();
                    _context.SaveChanges();
                }

                return Json(true);
            }
            else
            {
                return Json(false);
            }
        }

        // GET: Stock/SellOrGiftMasters
        public async Task<IActionResult> Index()
        {
            var stocksDbContext = _context.SellOrGiftMasters.Include(s => s.SellOrGiftMasterStatuss).Include(s => s.SellOrGiftMasterTypes);
            return View(await stocksDbContext.ToListAsync());
        }

        // GET: Stock/SellOrGiftMasters/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sellOrGiftMasters = await _context.SellOrGiftMasters
                .Include(s => s.SellOrGiftMasterStatuss)
                .Include(s => s.SellOrGiftMasterTypes)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sellOrGiftMasters == null)
            {
                return NotFound();
            }

            return View(sellOrGiftMasters);
        }

        public IActionResult SellReferenceDetailsList(bool IsReserved)
        {
            if (IsReserved == true)
            {
                var data = _context.SellReferenceDetailss.Include(a => a.Custdys.Item).Include(a => a.Custdys).Where(x => x.WhoBookingNationalID == User.Identity.GetUserName() && x.FlagForSell == 1 && x.SellOrGiftMasterID == 0).ToList();

                return View(data);
            }
            else
            {
                long[] ReturnRequestMastersIDs = _context.SellReferenceMasterss.Where(a => a.EndDateG < DateTime.Now).Select(a => a.ID).ToArray();

                var data = _context.SellReferenceDetailss.Include(a => a.Custdys.Item).Include(a => a.Custdys).Where(x => x.FlagForSell == 0 && x.SellOrGiftMasterID == 0 && ReturnRequestMastersIDs.Contains(x.SellReferenceItemsMasterID)).ToList(); 
                return View(data);
            }
        }


        public JsonResult selectionItem(int SellReferenceDetailsID, bool IsReserved)
        {
            var SellReferenceDetailss2 = _context.SellReferenceDetailss.Where(x => x.ID == SellReferenceDetailsID).FirstOrDefault();
            if (IsReserved == true)
            {
                SellReferenceDetailss2.FlagForSell = 1;
                SellReferenceDetailss2.WhoBookingNationalID = User.Identity.GetUserName();
            }
            else
            {
                SellReferenceDetailss2.FlagForSell = 0;
                SellReferenceDetailss2.WhoBookingNationalID = "";
            }

            _context.SaveChangesAsync();
            var success = 1;
            return Json(new { success });
        }

        public static int GenerateRandomInt(int min, int max)
        {
            int _min = min;//1000;
            int _max = max;// 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }
        
      //  [ClaimRequirement(ClaimTypes.Role, "Return.SellReferenceMastersses")]
        // GET: Stock/SellOrGiftMasters/Create
        public IActionResult Create()
        { 

            ViewData["SellOrGiftMasterTypesID"] = new SelectList(_context.SellOrGiftMasterTypes, "Id", "TypeName"); 
            return View();
        }

        // POST: Stock/SellOrGiftMasters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SellOrGiftMasters SellOrGiftMaster)
        {
            string activateCode = GenerateRandomInt(1000, 9999).ToString();
            int TypeID = 0;
            SellOrGiftMaster.SellOrGiftMasterStatusId = 1;
            if(SellOrGiftMaster.SellOrGiftMasterTypeId == 1)
            {
                SellOrGiftMaster.Amount = 0;
                TypeID = 2;
            } 
            else
            {
                TypeID = 3; 
            }

            SellOrGiftMaster.Code = activateCode;
            SellOrGiftMaster.CreationDate = DateTime.Now;
            SellOrGiftMaster.CreatedBy = User.Identity.GetUserName();
            _context.Add(SellOrGiftMaster);
            await _context.SaveChangesAsync();
             
            var SellReferenceDetails = _context.SellReferenceDetailss.Where(a => a.SellOrGiftMasterID == 0 && a.FlagForSell == 1  && a.WhoBookingNationalID == User.Identity.GetUserName()).ToList();

            int Quant = 0;
            foreach (var item in SellReferenceDetails)
            {
                item.SellReferenceDetailsStatusID = TypeID;
                item.FlagForSell = 2;
                item.SellOrGiftMasterID = SellOrGiftMaster.Id;
                item.ModifiedBy = User.Identity.GetUserName();
                item.ModifiedDate = DateTime.Now; 
                await _context.SaveChangesAsync(); 
                Quant = Quant + 1;
            }
            SellOrGiftMaster.Quantity = Quant;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(SellOrGiftMastersOrders));
        }

        // GET: Stock/SellOrGiftMasters/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sellOrGiftMasters = await _context.SellOrGiftMasters.FindAsync(id);
            if (sellOrGiftMasters == null)
            {
                return NotFound();
            }
            ViewData["SellOrGiftMasterStatusId"] = new SelectList(_context.SellOrGiftMasterStatuss, "Id", "Id", sellOrGiftMasters.SellOrGiftMasterStatusId);
            ViewData["SellOrGiftMasterTypeId"] = new SelectList(_context.SellOrGiftMasterTypes, "Id", "Id", sellOrGiftMasters.SellOrGiftMasterTypeId);
            return View(sellOrGiftMasters);
        }

        // POST: Stock/SellOrGiftMasters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,SellOrGiftMasterTypeId,Amount,PlaceName,DelegateName,DelegateMobail,DelegateEmail,Code,FileEntity,FileForm7,Quantity,SellOrGiftMasterStatusId,CreatedBy,CreationDate,ModifiedBy,ModifiedDate")] SellOrGiftMasters sellOrGiftMasters)
        {
            if (id != sellOrGiftMasters.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sellOrGiftMasters);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SellOrGiftMastersExists(sellOrGiftMasters.Id))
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
            ViewData["SellOrGiftMasterStatusId"] = new SelectList(_context.SellOrGiftMasterStatuss, "Id", "Id", sellOrGiftMasters.SellOrGiftMasterStatusId);
            ViewData["SellOrGiftMasterTypeId"] = new SelectList(_context.SellOrGiftMasterTypes, "Id", "Id", sellOrGiftMasters.SellOrGiftMasterTypeId);
            return View(sellOrGiftMasters);
        }

        // GET: Stock/SellOrGiftMasters/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sellOrGiftMasters = await _context.SellOrGiftMasters
                .Include(s => s.SellOrGiftMasterStatuss)
                .Include(s => s.SellOrGiftMasterTypes)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sellOrGiftMasters == null)
            {
                return NotFound();
            }

            return View(sellOrGiftMasters);
        }

        // POST: Stock/SellOrGiftMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var sellOrGiftMasters = await _context.SellOrGiftMasters.FindAsync(id);
            _context.SellOrGiftMasters.Remove(sellOrGiftMasters);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SellOrGiftMastersExists(long id)
        {
            return _context.SellOrGiftMasters.Any(e => e.Id == id);
        }
    }
}
