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
    public class SellReferenceMasterssesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStockService _stockService;
        private readonly StocksDbContext _context;

        public SellReferenceMasterssesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _stockService = stockService;
        }

        // GET: Stock/SellReferenceMastersses
        public async Task<IActionResult> Index()
        {
            var stocksDbContext = _context.SellReferenceMasterss.Include(s => s.Items).Include(s => s.Warehouses);
            return View(await stocksDbContext.ToListAsync());
        }

        // GET: Stock/SellReferenceMastersses/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sellReferenceMasterss = await _context.SellReferenceMasterss
                .Include(s => s.Items)
                .Include(s => s.Warehouses)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (sellReferenceMasterss == null)
            {
                return NotFound();
            }

            return View(sellReferenceMasterss);
        }

        public IActionResult SelectedItemsFromSellFromCustdyList(int fromWarehousesID, bool IsReserved, int ItemId)
        {
            if (IsReserved == true)
            {
                var data = _context.Custdys.Include(a => a.Item).Where(x => x.Active == true && x.BookForSaleByNationalID == User.Identity.GetUserName() && x.FlagForSell == 1 && x.ItemStatusID == 5 && x.WarehouseID == fromWarehousesID && x.ItemID == ItemId).ToList();

                return View(data);
            }
            else
            {
                var data = _context.Custdys.Include(a => a.Item).Where(x => x.Active == true && x.ItemStatusID == 5 && x.FlagForSell == 0 && x.WarehouseID == fromWarehousesID && x.ItemID == ItemId).ToList();
                return View(data);
            }
        }

        public JsonResult selectionItem(int Custdyid, bool IsReserved)
        {
            var CustdysSelection2 = _context.Custdys.Where(x => x.ID == Custdyid).FirstOrDefault();
            if(IsReserved == true)
            {
                CustdysSelection2.FlagForSell = 1;
                CustdysSelection2.BookForSaleByNationalID = User.Identity.GetUserName();
            }
            else
            {
                CustdysSelection2.FlagForSell = 0;
                CustdysSelection2.BookForSaleByNationalID = ""; 
            }
            
            _context.SaveChangesAsync();
            var success = 1;
            return Json(new { success });
        }

       // [ClaimRequirement(ClaimTypes.Role, "Return.SellReferenceMastersses")]
        public IActionResult SellRefenanceOrders()
        {
            int Page = 1;
            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> RequestDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var SellReferenceMasterss = await _context.SellReferenceMasterss
                .Include(m => m.Items)
                .Include(m => m.Warehouses) 
                .FirstOrDefaultAsync(m => m.ID == id);
            if (SellReferenceMasterss == null)
            {
                return NotFound();
            }

            return Json(new { SellReferenceMasters = SellReferenceMasterss });
        }

        public async Task<IActionResult> SellRefenanceOrdersDetailsList(int id)
        {
            var data = await _context.SellReferenceDetailss.Where(x => x.SellReferenceItemsMasterID == id).Include(t => t.Custdys).Include(t => t.Custdys.Item).Include(t => t.Custdys.Item.ItemsGroup).ToListAsync();
            return View(data);
        }


        public async Task<IActionResult> SellRefenanceOrdersList(int Pages, int Takes, int searchText, string searchval)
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

                total = _context.SellReferenceMasterss.Include(t => t.Warehouses).Include(t => t.Items).Where(x => x.ID == Convert.ToInt32(searchval.Trim())).Count();
                var data = await _context.SellReferenceMasterss.Include(t => t.Warehouses).Include(t => t.Items).Where(x => x.ID == Convert.ToInt32(searchval.Trim())).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);

                total = _context.SellReferenceMasterss.Include(t => t.Warehouses).Include(t => t.Items).Count();
                var data = await _context.SellReferenceMasterss.Include(t => t.Warehouses).Include(t => t.Items).OrderByDescending(x => x.ID).Skip(skip).Take(Takes).ToListAsync();
                return View(data);
            }
        }

        // GET: Stock/SellReferenceMastersses/Create
        
      //  [ClaimRequirement(ClaimTypes.Role, "Return.SellReferenceMastersses")]
        public IActionResult Create()
        {
            long[] WarehouseID = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName()).Select(a => a.WarehouseID).ToArray();

            ViewData["FromWarehousesID"] = new SelectList(_context.Warehouse.Where(x => x.WarehouseNatureID == 4 && WarehouseID.Contains(x.WarehouseID)), "WarehouseID", "WarehouseName");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            return View();
        }

        // GET: Stock/SellReferenceMastersses/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sellReferenceMasterss = await _context.SellReferenceMasterss.FindAsync(id);
            if (sellReferenceMasterss == null)
            {
                return NotFound();
            }
            ViewData["ItemID"] = new SelectList(_context.Item, "ItemID", "Code", sellReferenceMasterss.ItemID);
            ViewData["FromWarehousesID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", sellReferenceMasterss.FromWarehousesID);
            return View(sellReferenceMasterss);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SellReferenceMasterss SellReferenceMasters)
        {
            SellReferenceMasters.StartDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(SellReferenceMasters.StartDateH));
            SellReferenceMasters.EndDateG = Convert.ToDateTime(AppHelper.GetGregorianDateString(SellReferenceMasters.EndDateH));
            SellReferenceMasters.CreationDate = DateTime.Now;
            SellReferenceMasters.CreatedBy = User.Identity.GetUserName();
            _context.Add(SellReferenceMasters);
            await _context.SaveChangesAsync();

            SellReferenceMasterLogss SellReferenceMasterLogs = new SellReferenceMasterLogss();
            SellReferenceMasterLogs.MasterID = SellReferenceMasters.ID;
            SellReferenceMasterLogs.NationalID = User.Identity.GetUserName(); 
            SellReferenceMasterLogs.CreationDate = DateTime.Now;
            _context.Add(SellReferenceMasterLogs);
            await _context.SaveChangesAsync();

            var Custdy = _context.Custdys.Where(a => a.WarehouseID == SellReferenceMasters.FromWarehousesID && a.ItemID == SellReferenceMasters.ItemID && a.FlagForSell == 1 && a.BookForSaleByNationalID == User.Identity.GetUserName()).ToList();

            int Quant = 0;
            foreach (var item in Custdy)
            {
                SellReferenceDetailss SellReferenceDetails = new SellReferenceDetailss();
                SellReferenceDetails.SellReferenceItemsMasterID = SellReferenceMasters.ID;
                SellReferenceDetails.SellReferenceDetailsStatusID = 1;
                SellReferenceDetails.CustdyId = item.ID;
                SellReferenceDetails.CreationDate = DateTime.Now;
                SellReferenceDetails.CreatedBy = User.Identity.GetUserName();
                item.SellReferenceMasterID = SellReferenceMasters.ID;
                item.FlagForSell = 2;
                _context.Add(SellReferenceDetails);
                await _context.SaveChangesAsync();

                SellReferenceDetailsLogss SellReferenceDetailsLogs = new SellReferenceDetailsLogss();
                SellReferenceDetailsLogs.MasterID = SellReferenceMasters.ID;
                SellReferenceDetailsLogs.DetailsID = SellReferenceDetails.ID;
                SellReferenceDetailsLogs.NationalID = User.Identity.GetUserName();
                SellReferenceDetailsLogs.CreationDate = DateTime.Now;
                _context.Add(SellReferenceDetailsLogs);
                await _context.SaveChangesAsync();
                Quant = Quant + 1;
            }
            SellReferenceMasters.Quantity = Quant;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(SellRefenanceOrders));
        }

        // POST: Stock/SellReferenceMastersses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("ID,StartDateG,StartDateH,EndDateG,EndDateH,FileApprovedOfDewan,AreaName,ManagerName,ManagerMobail,ManagerEmail,Quantity,Note,FromWarehousesID,ItemID,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] SellReferenceMasterss sellReferenceMasterss)
        {
            if (id != sellReferenceMasterss.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sellReferenceMasterss);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SellReferenceMasterssExists(sellReferenceMasterss.ID))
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
            ViewData["ItemID"] = new SelectList(_context.Item, "ItemID", "Code", sellReferenceMasterss.ItemID);
            ViewData["FromWarehousesID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName", sellReferenceMasterss.FromWarehousesID);
            return View(sellReferenceMasterss);
        }

        // GET: Stock/SellReferenceMastersses/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sellReferenceMasterss = await _context.SellReferenceMasterss
                .Include(s => s.Items)
                .Include(s => s.Warehouses)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (sellReferenceMasterss == null)
            {
                return NotFound();
            }

            return View(sellReferenceMasterss);
        }

        // POST: Stock/SellReferenceMastersses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var sellReferenceMasterss = await _context.SellReferenceMasterss.FindAsync(id);
            _context.SellReferenceMasterss.Remove(sellReferenceMasterss);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SellReferenceMasterssExists(long id)
        {
            return _context.SellReferenceMasterss.Any(e => e.ID == id);
        }
    }
}
