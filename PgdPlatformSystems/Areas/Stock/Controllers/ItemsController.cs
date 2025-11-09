using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PgdPlatformSystems.Areas.Stock.Models;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;
using Stocks.Services.Models;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class ItemsController : Controller
    {
        private readonly StocksDbContext _context;
        private readonly IStockService _stockService;

        public ItemsController(StocksDbContext context, IStockService stockService)
        { 
            _context = context;
            _stockService = stockService;
        }

        // GET: Stock/Items
        public async Task<IActionResult> ItemList()
        {
            var stocksDbContext = _context.Item.Include(i => i.ItemsGroup).Include(i => i.ItemsType).Include(i => i.Mensuration);
            return View(await stocksDbContext.ToListAsync());
        }

 
        public IActionResult Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        // GET: Stock/Items/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var items = await _context.Item
                .Include(i => i.ItemsGroup)
                .Include(i => i.ItemsType)
                .Include(i => i.Mensuration)
                .FirstOrDefaultAsync(m => m.ItemID == id);
            if (items == null)
            {
                return NotFound();
            }

            return View(items);
        }

        // GET: Stock/Items/Create
        public IActionResult Create()
        {
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            ViewData["TypeId"] = new SelectList(_context.ItemsType, "Id", "Name");
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName");
            return View();
        }

        // POST: Stock/Items/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Items items)
        {
            if (ModelState.IsValid)
            {
                _context.Add(items);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName", items.GroupId);
            ViewData["TypeId"] = new SelectList(_context.ItemsType, "Id", "Name", items.TypeId);
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName", items.MensurationMovementID);
            return View(items);
        }

        // GET: Stock/Items/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var items = await _context.Item.FindAsync(id);
            if (items == null)
            {
                return NotFound();
            }
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName", items.GroupId);
            ViewData["TypeId"] = new SelectList(_context.ItemsType, "Id", "Name", items.TypeId);
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName", items.MensurationMovementID);
            return View(items);
        }

        // POST: Stock/Items/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("ItemID,Code,BarCode,CompanyBarCode,Name,Description,GroupId,TypeId,MensurationID,VirtualReceivingUnitId,VirtualExchangeUnitId,Custody,IsActive,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] Items items)
        {
            if (id != items.ItemID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(items);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ItemsExists(items.ItemID))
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
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName", items.GroupId);
            ViewData["TypeId"] = new SelectList(_context.ItemsType, "Id", "Name", items.TypeId);
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName", items.MensurationMovementID);
            return View(items);
        }

        // GET: Stock/Items/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var items = await _context.Item
                .Include(i => i.ItemsGroup)
                .Include(i => i.ItemsType)
                .Include(i => i.Mensuration)
                .FirstOrDefaultAsync(m => m.ItemID == id);
            if (items == null)
            {
                return NotFound();
            }

            return View(items);
        }

        // POST: Stock/Items/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var items = await _context.Item.FindAsync(id);
            _context.Item.Remove(items);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ItemsExists(long id)
        {
            return _context.Item.Any(e => e.ItemID == id);
        }
    }
}
