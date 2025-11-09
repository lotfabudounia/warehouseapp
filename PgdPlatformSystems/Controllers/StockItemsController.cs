using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Stocks.Services.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PgdPlatformApis.Models;
using EmployeeInfo.Models;

using Microsoft.AspNetCore.Mvc.Rendering;

namespace PgdPlatformSystems.Controllers
{
    public class StockItemsController : Controller
    {
        // GET: ItemsController
        private readonly IHttpContextAccessor _httpContextAccessor;
        public StockItemsController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<ActionResult> Index()
        {
            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }
        public async Task<ActionResult> StockItemsList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            if (searchval == null)
                searchval = "0";
            ListResponse<Items> data = new ListResponse<Items>();
            string URl = "https://localhost:44340/api/Items/";
            URl += Pages + "/" + Takes+"/"+ searchText +"/"+ searchval;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(URl))
                {
                    var apiResponse = await response.Content.ReadAsStringAsync();

                    data = JsonConvert.DeserializeObject<ListResponse<Items>>(apiResponse);
                }

            }
            string paging = pg.Pagination(Convert.ToInt32(data.recordsTotal), Pages, Takes, 1, "", "StockItems", "/Index", "");
            ViewBag.Paging = paging;
            return View(data);
        }

        // GET: ItemsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ItemsController/Create
        public async Task<ActionResult> Create( )
        {
            //SettingLookups data = new SettingLookups();
            string URl = "https://localhost:44340/api/ItemsLookups";
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(URl))
                {
                    var apiResponse = await response.Content.ReadAsStringAsync();

                    var dataw = JsonConvert.DeserializeObject<List<ItemsGroups>>(apiResponse);
                }
            }

            return View();
        }

        // POST: ItemsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Items items,IFormFile formFile)
        {
            try
            {
                //var data = JsonConvert.(data);
                string json = JsonConvert.SerializeObject(items);
                string URl = "https://localhost:44340/api/Items/";
                StringContent httpContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.PostAsync(URl, httpContent);
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ItemsController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ItemsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ItemsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ItemsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
