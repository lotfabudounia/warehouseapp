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
    public class AttributesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public AttributesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/Attributes
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksAttributesList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.Attribute.Where(x => x.AttributeName.Contains(searchval)).Count();
                        var data = _context.Attribute.Where(x => x.AttributeName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "Attributes", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                }
            }
            else
            {


                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Attribute.Count();
                var data = _context.Attribute.Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "Attributes", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }
        // GET: Stock/Attributes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attributes = await _context.Attribute
                .FirstOrDefaultAsync(m => m.AttributeID == id);
            if (attributes == null)
            {
                return NotFound();
            }

            return View(attributes);
        }

        // GET: Stock/Attributes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/Attributes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AttributeID,AttributeName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] Attributes attributes)
        {
            if (ModelState.IsValid)
            {
                attributes.CreationDate = DateTime.Now;
                _context.Add(attributes);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(attributes);
        }

        // GET: Stock/Attributes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attributes = await _context.Attribute.FindAsync(id);
            if (attributes == null)
            {
                return NotFound();
            }
            return View(attributes);
        }

        // POST: Stock/Attributes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AttributeID,AttributeName,Description,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] Attributes attributes)
        {
            if (id != attributes.AttributeID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(attributes);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AttributesExists(attributes.AttributeID))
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
            return View(attributes);
        }

        // GET: Stock/Attributes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attributes = await _context.Attribute
                .FirstOrDefaultAsync(m => m.AttributeID == id);
            if (attributes == null)
            {
                return NotFound();
            }

            return View(attributes);
        }

        // POST: Stock/Attributes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var attributes = await _context.Attribute.FindAsync(id);
            _context.Attribute.Remove(attributes);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AttributesExists(long id)
        {
            return _context.Attribute.Any(e => e.AttributeID == id);
        }
    }
}
