using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class RequestDetailsController : Controller
    {
        private readonly StocksDbContext _context;

        public RequestDetailsController(StocksDbContext context)
        {
            _context = context;
        }

        // GET: Stock/RequestDetails
        public async Task<IActionResult> Index()
        {
            var stocksDbContext = _context.RequestDetail.Include(r => r.Item).Include(r => r.ItemsGroup).Include(r => r.RequestMasters).Include(r => r.RequestStatusDetails);
            return View(await stocksDbContext.ToListAsync());
        }

        // GET: Stock/RequestDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestDetail = await _context.RequestDetail
                .Include(r => r.Item)
                .Include(r => r.ItemsGroup)
                .Include(r => r.RequestMasters)
                .Include(r => r.RequestStatusDetails)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (requestDetail == null)
            {
                return NotFound();
            }

            return View(requestDetail);
        }

        // GET: Stock/RequestDetails/Create
        public IActionResult Create()
        {
            ViewData["ItemID"] = new SelectList(_context.Item, "ItemID", "Code");
            ViewData["GroupID"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            ViewData["RequestID"] = new SelectList(_context.RequestMasters, "Id", "Id");
            ViewData["StatisID"] = new SelectList(_context.RequestStatuss, "Id", "StatusName");
            return View();
        }

        // POST: Stock/RequestDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RequestID,StatisID,GroupID,ItemID,Description,Quantity,SuppliedApproved,ReasonRefuse,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] RequestDetail requestDetail)
        {
            if (ModelState.IsValid)
            {
                _context.Add(requestDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ItemID"] = new SelectList(_context.Item, "ItemID", "Code", requestDetail.ItemID);
            ViewData["GroupID"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName", requestDetail.GroupID);
            ViewData["RequestID"] = new SelectList(_context.RequestMasters, "Id", "Id", requestDetail.RequestID);
            ViewData["StatisID"] = new SelectList(_context.RequestStatuss, "Id", "StatusName", requestDetail.StatusID);
            return View(requestDetail);
        }

        // GET: Stock/RequestDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestDetail = await _context.RequestDetail.FindAsync(id);
            if (requestDetail == null)
            {
                return NotFound();
            }
            ViewData["ItemID"] = new SelectList(_context.Item, "ItemID", "Code", requestDetail.ItemID);
            ViewData["GroupID"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName", requestDetail.GroupID);
            ViewData["RequestID"] = new SelectList(_context.RequestMasters, "Id", "Id", requestDetail.RequestID);
            ViewData["StatisID"] = new SelectList(_context.RequestStatuss, "Id", "StatusName", requestDetail.StatusID);
            return View(requestDetail);
        }

        // POST: Stock/RequestDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RequestID,StatisID,GroupID,ItemID,Description,Quantity,SuppliedApproved,ReasonRefuse,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] RequestDetail requestDetail)
        {
            if (id != requestDetail.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(requestDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RequestDetailExists(requestDetail.Id))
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
            ViewData["ItemID"] = new SelectList(_context.Item, "ItemID", "Code", requestDetail.ItemID);
            ViewData["GroupID"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName", requestDetail.GroupID);
            ViewData["RequestID"] = new SelectList(_context.RequestMasters, "Id", "Id", requestDetail.RequestID);
            ViewData["StatisID"] = new SelectList(_context.RequestStatuss, "Id", "StatusName", requestDetail.StatusID);
            return View(requestDetail);
        }

        // GET: Stock/RequestDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestDetail = await _context.RequestDetail
                .Include(r => r.Item)
                .Include(r => r.ItemsGroup)
                .Include(r => r.RequestMasters)
                .Include(r => r.RequestStatusDetails)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (requestDetail == null)
            {
                return NotFound();
            }

            return View(requestDetail);
        }

        // POST: Stock/RequestDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var requestDetail = await _context.RequestDetail.FindAsync(id);
            _context.RequestDetail.Remove(requestDetail);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RequestDetailExists(int id)
        {
            return _context.RequestDetail.Any(e => e.Id == id);
        }
    }
}
