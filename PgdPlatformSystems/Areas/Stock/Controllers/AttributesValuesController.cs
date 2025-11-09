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
    public class AttributesValuesController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;

        public AttributesValuesController(StocksDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // GET: Stock/AttributesValues
        public async Task<IActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> StocksAttributesValuesList(int Pages, int Takes, int searchText, string searchval)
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
                        total = _context.AttributesValue.Include(t => t.Attribute).Where(x => x.AttributeValueName.Contains(searchval)).Count();
                        var data = _context.AttributesValue.Include(t => t.Attribute).Where(x => x.AttributeValueName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "AttributesValues", "/Index", "");
                        ViewBag.Paging = paging;
                        return View(data);
                    case 2:
                        total = _context.AttributesValue.Include(t => t.Attribute).Where(x => x.Attribute.AttributeName.Contains(searchval)).Count();
                        var data2 = _context.AttributesValue.Include(t => t.Attribute).Where(x => x.Attribute.AttributeName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "AttributesValues", "/Index", "");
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
                total = _context.AttributesValue.Include(t => t.Attribute).Count();
                var data = _context.AttributesValue.Include(t => t.Attribute).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "AttributesValues", "/Index", "");
                ViewBag.Paging = paging;
                return View(data);
            }
            return View();

        }

        // GET: Stock/AttributesValues/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            ViewData["AttributeID"] = new SelectList(_context.Attribute, "AttributeID", "AttributeName");

            var attributesValues = await _context.AttributesValue
                .Include(a => a.Attribute)
                .FirstOrDefaultAsync(m => m.AttributesValueID == id);
            if (attributesValues == null)
            {
                return NotFound();
            }

            return View(attributesValues);
        }

        // GET: Stock/AttributesValues/Create
        public IActionResult Create()
        {
            ViewData["AttributeID"] = new SelectList(_context.Attribute, "AttributeID", "AttributeName");
            return View();
        }


        public JsonResult CheckAboutAttributeValueName(int AttributeID,string AttributeValueName)
        {
            var data = _context.AttributesValue.Where(a => a.AttributeValueName == AttributeValueName && a.AttributeID == AttributeID).Count();

            var success = 1;
            if (data > 0)
            {
                success = 2;
            }

            return Json(new { success });
        }

        // POST: Stock/AttributesValues/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AttributesValueID,AttributeValueName,AttributeID,Description,IsActive,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] AttributesValues attributesValues)
        {
            if (ModelState.IsValid)
            {
                attributesValues.CreationDate = DateTime.Now;
                _context.Add(attributesValues);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AttributeID"] = new SelectList(_context.Attribute, "AttributeID", "AttributeName", attributesValues.AttributeID);
            return View(attributesValues);
        }

        // GET: Stock/AttributesValues/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attributesValues = await _context.AttributesValue.FindAsync(id);
            ViewData["AttributeID"] = new SelectList(_context.Attribute, "AttributeID", "AttributeName", attributesValues.AttributeID);
            if (attributesValues == null)
            {
                return NotFound();
            }
            
            return View(attributesValues);
        }

        // POST: Stock/AttributesValues/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("AttributesValueID,AttributeValueName,AttributeID,Description,IsActive,CreationDate,CreatedBy,ModifiedDate,ModifiedBy")] AttributesValues attributesValues)
        {
            if (id != attributesValues.AttributesValueID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(attributesValues);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AttributesValuesExists(attributesValues.AttributesValueID))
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
            ViewData["AttributeID"] = new SelectList(_context.Attribute, "AttributeID", "AttributeName", attributesValues.AttributeID);
            return View(attributesValues);
        }

        // GET: Stock/AttributesValues/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attributesValues = await _context.AttributesValue
                .Include(a => a.Attribute)
                .FirstOrDefaultAsync(m => m.AttributesValueID == id);
            if (attributesValues == null)
            {
                return NotFound();
            }

            return View(attributesValues);
        }

        // POST: Stock/AttributesValues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var attributesValues = await _context.AttributesValue.FindAsync(id);
            _context.AttributesValue.Remove(attributesValues);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AttributesValuesExists(long id)
        {
            return _context.AttributesValue.Any(e => e.AttributesValueID == id);
        }
    }
}
