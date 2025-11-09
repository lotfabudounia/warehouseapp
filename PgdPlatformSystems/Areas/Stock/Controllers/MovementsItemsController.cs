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


namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class MovementsItemsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public MovementsItemsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/MovementsItems
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksMovementsItemsList(int Pages, int Takes, int searchText, string searchval)
        {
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
                        total = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(x => x.Movement.Description.Contains(searchval)).Count();
                        var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(x => x.Movement.Description.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "MovementsItems", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                    case 2:
                        total = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(x => x.Item.Name.Contains(searchval)).Count();
                        var data2 = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Where(x => x.Item.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "MovementsItems", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data2); 
                }
            }
            else
            { 
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Count();
                var data = _context.MovementsItem.Include(t => t.Movement).Include(t => t.Item).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "MovementsItems", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/MovementsItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["MovementId"] = new SelectList(_context.Movment, "ID", "Description");
            var movementsItems = await _context.MovementsItem
                .Include(m => m.Item)
                .Include(m => m.Movement)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movementsItems == null)
            {
                return NotFound();
            }

            return View(movementsItems);
        }

         
            // GET: Stock/MovementsItems/Create
            public IActionResult Create()
        {
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["MovementId"] = new SelectList(_context.Movment, "ID", "Description");
            ViewData["WarehouseID"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            ViewData["ID"] = new SelectList(_context.Supplier, "ID", "Name");
            //ViewData["Id"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            return View();
        }

        // POST: Stock/MovementsItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,BarCode,CompanyBarCode,MovementId,Description,ItemId,Quantity,Price,CreationDate,CreatedBy,ModifiedDate,ModifiedBy,Note")] MovementsItems movementsItems)
        {
            if (ModelState.IsValid)
            { 
                movementsItems.CreationDate = DateTime.Now;
                _context.Add(movementsItems);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            if (movementsItems.ItemId == 0)
            {
                return RedirectToAction(nameof(Create));
            }
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name", movementsItems.ItemId);
            ViewData["MovementId"] = new SelectList(_context.Movment, "ID", "Description", movementsItems.MovementId);
            ViewData["WarehouseID"] = new SelectList(_context.Movment, "WarehouseID", "WarehouseName", movementsItems.Movement.Warehouse.WarehouseID);
            //ViewData["ID"] = new SelectList(_context.Movment, "ID", "Name", movementsItems.Movement.Supplier.ID);
            return View(movementsItems);
        }

        // GET: Stock/MovementsItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movementsItems = await _context.MovementsItem.FindAsync(id);
            if (movementsItems == null)
            {
                return NotFound();
            }
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name", movementsItems.ItemId);
            ViewData["MovementId"] = new SelectList(_context.Movment, "ID", "Description", movementsItems.MovementId);
            return View(movementsItems);
        }

        // POST: Stock/MovementsItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,BarCode,CompanyBarCode,MovementId,Description,ItemId,Quantity,Price,CreationDate,CreatedBy,ModifiedDate,ModifiedBy,Note")] MovementsItems movementsItems)
        {
            if (id != movementsItems.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movementsItems);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovementsItemsExists(movementsItems.ID))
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
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemID", "Name", movementsItems.ItemId);
            ViewData["MovementId"] = new SelectList(_context.Movment, "ID", "Description", movementsItems.MovementId);
            return View(movementsItems);
        }

        // GET: Stock/MovementsItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movementsItems = await _context.MovementsItem
                .Include(m => m.Item)
                .Include(m => m.Movement)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movementsItems == null)
            {
                return NotFound();
            }

            return View(movementsItems);
        }

        // POST: Stock/MovementsItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movementsItems = await _context.MovementsItem.FindAsync(id);
            _context.MovementsItem.Remove(movementsItems);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovementsItemsExists(int id)
        {
            return _context.MovementsItem.Any(e => e.ID == id);
        }
    }
}
