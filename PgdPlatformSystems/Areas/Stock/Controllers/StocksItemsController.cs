using EmployeeInfo.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PgdPlatformApis.Models;
using PgdPlatformSystems.Areas.Stock.Models;
using PgdPlatformSystems.Services;
using Stocks.Services.Data;
using Stocks.Services.Data.Entities;
using Stocks.Services.IServices;
using Stocks.Services.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using OfficeOpenXml;

namespace PgdPlatformSystems.Areas.Stock.Controllers
{
    [Area("Stock")]
    public class StocksItemsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StocksDbContext _context;
        private readonly IStockService _stockService;

        public StocksItemsController(StocksDbContext context, IHttpContextAccessor httpContextAccessor, IStockService stockService)
        {
            _httpContextAccessor = httpContextAccessor; 
            _context = context;
            _stockService = stockService;
        }

        
        public IActionResult Dashboard()
        {

            var DashbordList = new List<HepDeskDashbord>();
            var Dashbord = new HepDeskDashbord();

            int RegionId = 1;

            var ColumnChartOptions = _stockService.GetColumnChartDataItemsCountByQuantityStatus(RegionId);

            var seriesName1 = ColumnChartOptions.Where(a => a.QuantityStatus == 0).Select(a => a.seriesName).FirstOrDefault();

            var seriesColorcode1 = ColumnChartOptions.Where(a => a.QuantityStatus == 0).Select(a => a.Colorcode).FirstOrDefault();

            var dataseries1 = ColumnChartOptions.Where(a => a.QuantityStatus == 0).Select(a => a.seriesData).ToList();

            var xaxiscategories = ColumnChartOptions.Where(a => a.QuantityStatus == 0).Select(a => a.xaxiscategories).ToList();



            var seriesColorcode2 = ColumnChartOptions.Where(a => a.QuantityStatus == 1).Select(a => a.Colorcode).FirstOrDefault();

            var seriesName2 = ColumnChartOptions.Where(a => a.QuantityStatus == 1).Select(a => a.seriesName).FirstOrDefault();

            var dataseries2 = ColumnChartOptions.Where(a => a.QuantityStatus == 1).Select(a => a.seriesData).ToList();




            Dashbord.ColumnChartOptions.series.Add(new series() { name = seriesName1, data = dataseries1 });
            Dashbord.ColumnChartOptions.series.Add(new series() { name = seriesName2, data = dataseries2 });
            Dashbord.ColumnChartOptions.colors.Add(seriesColorcode1);
            Dashbord.ColumnChartOptions.colors.Add(seriesColorcode2);

            Dashbord.ColumnChartOptions.xaxis.categories = xaxiscategories;
            Dashbord.ColumnChartOptions.yaxis.title.text = "عدد الطلبات";

            DashbordList.Add(Dashbord);


            Dashbord= new HepDeskDashbord();
            var options = _stockService.GetChartDataRequestCountByServiceProvider(1);
            int ColoreID = 0;
            foreach (DashbordWarehose item in options)
            {
                string ColoreName = "#6993FF"; 
                if(ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1; 

                Dashbord.PiechartOptions.series.Add(item.series);
                Dashbord.PiechartOptions.labels.Add(item.labels);
                Dashbord.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord);

            var Dashbord2 = new HepDeskDashbord();

            ColoreID = 0;
            var options2 = _stockService.GetChartDataRequestCountByServiceProvider(2);
            foreach (DashbordWarehose item in options2)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord2.PiechartOptions.series.Add(item.series);
                Dashbord2.PiechartOptions.labels.Add(item.labels);
                Dashbord2.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord2.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord2);

            var Dashbord3 = new HepDeskDashbord();

            ColoreID = 0;
            var options3 = _stockService.GetChartDataRequestCountByServiceProvider(3);
            foreach (DashbordWarehose item in options3)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;
                Dashbord3.PiechartOptions.series.Add(item.series);
                Dashbord3.PiechartOptions.labels.Add(item.labels);
                Dashbord3.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord3.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord3);

            var Dashbord4 = new HepDeskDashbord();

            ColoreID = 0;
            var options4 = _stockService.GetChartDataRequestCountByServiceProvider(4);
            foreach (DashbordWarehose item in options4)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord4.PiechartOptions.series.Add(item.series);
                Dashbord4.PiechartOptions.labels.Add(item.labels);
                Dashbord4.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord4.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord4);

            var Dashbord5 = new HepDeskDashbord();

            ColoreID = 0;
            var options5 = _stockService.GetChartDataRequestCountByServiceProvider(5);
            foreach (DashbordWarehose item in options5)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord5.PiechartOptions.series.Add(item.series);
                Dashbord5.PiechartOptions.labels.Add(item.labels);
                Dashbord5.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord5.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord5);

            var Dashbord6 = new HepDeskDashbord();

            ColoreID = 0;
            var options6 = _stockService.GetChartDataRequestCountByServiceProvider(6);
            foreach (DashbordWarehose item in options6)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord6.PiechartOptions.series.Add(item.series);
                Dashbord6.PiechartOptions.labels.Add(item.labels);
                Dashbord6.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord6.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord6);

            var Dashbord7 = new HepDeskDashbord();

            ColoreID = 0;
            var options7 = _stockService.GetChartDataRequestCountByServiceProvider(8);
            foreach (DashbordWarehose item in options7)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord7.PiechartOptions.series.Add(item.series);
                Dashbord7.PiechartOptions.labels.Add(item.labels);
                Dashbord7.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord7.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord7);

            var Dashbord8 = new HepDeskDashbord();

            ColoreID = 0;
            var options8 = _stockService.GetChartDataRequestCountByServiceProvider(9);
            foreach (DashbordWarehose item in options8)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord8.PiechartOptions.series.Add(item.series);
                Dashbord8.PiechartOptions.labels.Add(item.labels);
                Dashbord8.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord8.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord8);

            var Dashbord9 = new HepDeskDashbord();

            ColoreID = 0;
            var options9 = _stockService.GetChartDataRequestCountByServiceProvider(10);
            foreach (DashbordWarehose item in options9)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord9.PiechartOptions.series.Add(item.series);
                Dashbord9.PiechartOptions.labels.Add(item.labels);
                Dashbord9.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord9.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord9);

            var Dashbord10 = new HepDeskDashbord();

            ColoreID = 0;
            var options10 = _stockService.GetChartDataRequestCountByServiceProvider(11);
            foreach (DashbordWarehose item in options10)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord10.PiechartOptions.series.Add(item.series);
                Dashbord10.PiechartOptions.labels.Add(item.labels);
                Dashbord10.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord10.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord10);

            var Dashbord11 = new HepDeskDashbord();

            ColoreID = 0;
            var options11 = _stockService.GetChartDataRequestCountByServiceProvider(12);
            foreach (DashbordWarehose item in options11)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord11.PiechartOptions.series.Add(item.series);
                Dashbord11.PiechartOptions.labels.Add(item.labels);
                Dashbord11.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord11.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord11);

            var Dashbord12 = new HepDeskDashbord();

            ColoreID = 0;
            var options12 = _stockService.GetChartDataRequestCountByServiceProvider(14);
            foreach (DashbordWarehose item in options12)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord12.PiechartOptions.series.Add(item.series);
                Dashbord12.PiechartOptions.labels.Add(item.labels);
                Dashbord12.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord12.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord12);

            var Dashbord13 = new HepDeskDashbord();

            ColoreID = 0;
            var options13 = _stockService.GetChartDataRequestCountByServiceProvider(16);
            foreach (DashbordWarehose item in options13)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord13.PiechartOptions.series.Add(item.series);
                Dashbord13.PiechartOptions.labels.Add(item.labels);
                Dashbord13.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord13.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord13);

            var Dashbord14 = new HepDeskDashbord();

            ColoreID = 0;
            var options14 = _stockService.GetChartDataRequestCountByServiceProvider(23);
            foreach (DashbordWarehose item in options14)
            {
                string ColoreName = "#6993FF";
                if (ColoreID == 1)
                {
                    ColoreName = "#1BC5BD";
                }
                else if (ColoreID == 2)
                {
                    ColoreName = "#8950FC";
                }
                else if (ColoreID == 3)
                {
                    ColoreName = "#FFA800";
                }
                else if (ColoreID == 4)
                {
                    ColoreName = "#F64E60";
                }
                else if (ColoreID == 5)
                {
                    ColoreName = "#00FFFF";
                }
                else if (ColoreID == 6)
                {
                    ColoreName = "#ADD8E6";
                }
                else if (ColoreID == 7)
                {
                    ColoreName = "#800000";
                }
                else if (ColoreID == 8)
                {
                    ColoreName = "#008000";
                }
                else if (ColoreID == 9)
                {
                    ColoreName = "#808000";
                }
                else if (ColoreID == 10)
                {
                    ColoreName = "#C0C0C0";
                }
                ColoreID = ColoreID + 1;

                Dashbord14.PiechartOptions.series.Add(item.series);
                Dashbord14.PiechartOptions.labels.Add(item.labels);
                Dashbord14.PiechartOptions.colors.Add(ColoreName);
            }
            Dashbord14.PiechartOptions.responsive.Add(new responsive());

            DashbordList.Add(Dashbord14);

            return View(DashbordList);
        }

        // GET: Stock/StocksItems
        public async Task<IActionResult> Index()
        {
            ViewData["AttributeID"] = new SelectList(_context.Attribute, "AttributeID", "AttributeName");
            ViewData["AttributesValueID"] = new SelectList(_context.AttributesValue, "AttributesValueID", "AttributeValueName");
            ViewData["SupplyDepartmentId"] = new SelectList(_context.SupplyDepartments, "ID", "Name");

            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public async Task<IActionResult> LinkItems()
        {
            ViewData["ItemID2"] = new SelectList(_context.Item, "ItemID", "Name");
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");

            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public JsonResult SendItems(int? id)
        {
            var Items = _context.Item.Include(a => a.ItemsGroup).Where(x => x.ItemID == id).FirstOrDefault(); 
            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });

            var GetItem = SHAMELFetchData.GetItems(); 

            var Stat = SHAMELFetchData.AddItems(new()
            {
                ItemId = Convert.ToInt32(Items.ItemID),
                CategoryId = Items.GroupId,
                NameAr = Items.Name,
                NameEn = Items.Name,
                MinOrderPoint = Convert.ToInt32(Items.Minimum),
                MaxOrderPoint = Convert.ToInt32(Items.Maximum),
                OrderPoint = Convert.ToInt32(Items.Maximum),
            });
            if (Stat == true)
            {
                return Json(new { success = 1 });
            }
            else
            {
                return Json(new { success = 2 });
            }

        }

        public IActionResult ItemsOfDepartmentList(int id)
        {
            var data = _context.ItemsOfDepartment.Include(t => t.Item).Include(t => t.SupplyDepartment).Where(a => a.ItemID == id && a.IsActive == true);
            return View(data);
        }
        public JsonResult ActionDeleteDepartment(int id)
        {
            var ItemsOfDepartmentByID = _context.ItemsOfDepartment.Where(a => a.ID == id).FirstOrDefault();
            ItemsOfDepartmentByID.IsActive = false;
            ItemsOfDepartmentByID.ModifiedDate = DateTime.Now;
            ItemsOfDepartmentByID.ModifiedBy = User.Identity.GetUserName();
            _context.SaveChangesAsync();

            var success = 1;
            return Json(new { success });
        }

        public JsonResult ActionDepartmentForItem(long ItemID, int supplyDepartmentId)
        {
            ItemsOfDepartment AddItemsOfDepartment = new ItemsOfDepartment();

            var success = 1;
            var ItemsOfDepartmentCount = _context.ItemsOfDepartment.Where(a => a.ItemID == ItemID && a.SupplyDepartmentsID == supplyDepartmentId && a.IsActive == true).Count();
            var ItemsCount = _context.ItemsOfDepartment.Where(a => a.ItemID == ItemID && a.IsActive == true).Count();

            if (ItemsOfDepartmentCount > 0)
            {
                success = 2;
            } 
            else if(ItemsCount > 0)
            {
                success = 3;
            }
            else
            {
                AddItemsOfDepartment.ItemID = ItemID;
                AddItemsOfDepartment.SupplyDepartmentsID = supplyDepartmentId;
                AddItemsOfDepartment.IsActive = true;
                AddItemsOfDepartment.CreationDate = DateTime.Now;
                AddItemsOfDepartment.CreatedBy = User.Identity.GetUserName();
                _context.Add(AddItemsOfDepartment);
                _context.SaveChanges();
               
                success = 1; 
            }
            return Json(new { success });
        }


        public JsonResult CheckAboutItemName(string ItemName)
        {
            var data = _context.Item.Where(a => a.Name == ItemName).Count();

            var success = 1;
            if (data > 0)
            {
                success = 2;
            } 

            return Json(new { success });
        }

        public async Task<IActionResult> StocksItemsList(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            //int Page = 1;
            //int Take = 5;
            int skip = 0;
            string paging;
            int total = 0;
             
            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });
            //var SHAMELItems = SHAMELFetchData.GetItems();

            if (searchText > 0)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                switch (searchText)
                {
                    case 1:
                        total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.Name.Contains(searchval)).Count();
                        var data = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                        ViewBag.Paging = paging;

                        foreach (var item in data)
                        {
                            item.FalgSHAMEL = true;
                            //if (SHAMELItems.Where(a => a.Id == item.ItemID).Count() > 0)
                            //{
                            //    item.FalgSHAMEL = true;
                            //}
                            //else
                            //{
                            //    item.FalgSHAMEL = false;
                            //}
                        }

                        return View(data);
                    case 2:
                        total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.Description.Contains(searchval)).Count();
                        var data2 = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.Description.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                        ViewBag.Paging = paging;

                        foreach (var item in data2)
                        {
                            item.FalgSHAMEL = true;
                            //if (SHAMELItems.Where(a => a.Id == item.ItemID).Count() > 0)
                            //{
                            //    item.FalgSHAMEL = true;
                            //}
                            //else
                            //{
                            //    item.FalgSHAMEL = false;
                            //}
                        }

                        return View(data2);
                    case 3:
                        total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.ItemsGroup.ItemsGroupName.Contains(searchval)).Count();
                        var data3 = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.ItemsGroup.ItemsGroupName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                        ViewBag.Paging = paging;

                        foreach (var item in data3)
                        {
                            item.FalgSHAMEL = true;
                            //if (SHAMELItems.Where(a => a.Id == item.ItemID).Count() > 0)
                            //{
                            //    item.FalgSHAMEL = true;
                            //}
                            //else
                            //{
                            //    item.FalgSHAMEL = false;
                            //}
                        }

                        return View(data3);
                    case 4:
                        total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.ItemsType.Name.Contains(searchval)).Count();
                        var data4 = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.ItemsType.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                        ViewBag.Paging = paging;

                        foreach (var item in data4)
                        {
                            item.FalgSHAMEL = true;
                            //if (SHAMELItems.Where(a => a.Id == item.ItemID).Count() > 0)
                            //{
                            //    item.FalgSHAMEL = true;
                            //}
                            //else
                            //{
                            //    item.FalgSHAMEL = false;
                            //}
                        }

                        return View(data4);
                }
            }
            else
            { 
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Count();
                var data = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                ViewBag.Paging = paging;

                foreach (var item in data)
                {
                    item.FalgSHAMEL = true;
                    //if (SHAMELItems.Where(a => a.Id == item.ItemID).Count() > 0)
                    //{
                    //    item.FalgSHAMEL = true;
                    //}
                    //else
                    //{
                    //    item.FalgSHAMEL = false;
                    //}
                }

                return View(data);
            }
            return View(); 
        }


        public async Task<IActionResult> LinkItemsPrnt(int Pages, int Takes, int searchText, string searchval)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            //int Page = 1;
            //int Take = 5;
            int skip = 0;
            string paging;
            int total = 0;

            SHAMELFetchData SHAMELFetchData = new(new() { UserName = "e.3411.1", Password = "a123456*" });
            //var SHAMELItems = SHAMELFetchData.GetItems();

            if (searchText > 0)
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                switch (searchText)
                {
                    case 1:
                        total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.Name.Contains(searchval)).Count();
                        var data = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                        ViewBag.Paging = paging; 
                        return View(data);
                    case 2:
                        total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.Description.Contains(searchval)).Count();
                        var data2 = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.Description.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                        ViewBag.Paging = paging; 
                        return View(data2);
                    case 3:
                        total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.ItemsGroup.ItemsGroupName.Contains(searchval)).Count();
                        var data3 = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.ItemsGroup.ItemsGroupName.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                        ViewBag.Paging = paging;  
                        return View(data3);
                    case 4:
                        total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.ItemsType.Name.Contains(searchval)).Count();
                        var data4 = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(x => x.ItemsType.Name.Contains(searchval)).Skip(skip).Take(Takes);
                        paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                        ViewBag.Paging = paging; 
                        return View(data4);
                }
            }
            else
            {
                if (Pages == 1)
                    skip = 0;
                else
                    skip = ((Pages - 1) * Takes);
                total = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Count();
                var data = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Skip(skip).Take(Takes);
                paging = pg.Pagination(total, Pages, Takes, offset, "", "StocksItems", "/Index", "");
                ViewBag.Paging = paging; 
                return View(data);
            }
            return View();
        }

        public async Task<IActionResult> TotalQuantitieItems()
        {
            long[] WarehouseIDs = _context.WarehouseOfficial.Where(a => a.HR_EMP_ID == User.Identity.GetUserName() && a.Active == true).Select(a => a.WarehouseID).ToArray();
            int MJR_ST = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
        
            if (MJR_ST == 25)
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            }
            else
            {
                ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(a => WarehouseIDs.Contains(a.WarehouseID)), "WarehouseID", "WarehouseName");
            }

            //int MJR_ST = _context.HR_Employees.Where(a => a.nationalid == User.Identity.GetUserName()).Select(a => a.hrmjrstid).FirstOrDefault();
            // if(MJR_ST == 1)
            //{
            //    ViewData["WarehouseId"] = new SelectList(_context.Warehouse, "WarehouseID", "WarehouseName");
            //}
            //else
            //{
            //    ViewData["WarehouseId"] = new SelectList(_context.Warehouse.Where(a => a.HR_MJR_ST_ID == MJR_ST), "WarehouseID", "WarehouseName");
            //}

            ViewData["GroupId"] = new SelectList(_context.ItemsGroup.Where(x => x.IsActive == true && x.Mechanisms == false && x.SpareParts == false), "Id", "ItemsGroupName");

            int Page = 1;

            ViewBag.Page = Page;
            return View();
        }

        public IActionResult ItemsDetails(int Pages, long WarehouseID, long ItemID, string attrIds)
        {
            Paging pg = new Paging(_httpContextAccessor);
            int offset = 1;
            int skip = 0;
            int total = 0;
            string paging;

            if (Pages == 1)
                skip = 0;
            else
                skip = ((Pages - 1) * 15);

            total = _context.Custdys.Include(a => a.Item).Where(a => a.WarehouseID == WarehouseID && a.ItemID == ItemID && a.AttributeIds == attrIds && a.Active == true).Count();
            var data = _context.Custdys.Include(a => a.Item).Where(a => a.WarehouseID == WarehouseID && a.ItemID == ItemID && a.AttributeIds == attrIds && a.Active == true).Skip(skip).Take(15).ToList();
            paging = pg.Pagination(total, Pages, 15, offset, "", "StocksItems", "/Index", "");
            ViewBag.Paging = paging;

            return View(data);  
        }

        public IActionResult TotalQuantitieItemsList(long WarehouseID, long itemID, long groupId, string attributesValueID)
        {
           if (attributesValueID != "")
            {
                Regex nymber = new Regex(@"^\d+");
                var sp = attributesValueID.Split('-').OrderBy(x => Convert.ToInt32(nymber.Match(x).Value)).ThenBy(x => nymber.Replace(x, ""));

                attributesValueID = "";
                foreach (var t in sp)
                {
                    var AttName = _context.AttributesValue.Include(x => x.Attribute).Where(x => x.AttributesValueID == Convert.ToInt32(t)).Select(x => x.AttributeValueName + '/' + x.Attribute.AttributeName).FirstOrDefault();
                    if (attributesValueID == "")
                    {
                        attributesValueID = t;
                    }
                    else
                    {
                        attributesValueID = attributesValueID + "-" + t;
                    }
                }
            }

            var data = _context.TotalQuantitie.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Item.ItemsType).Include(t => t.ItemsStatuss).Include(t => t.Warehouse).Where(x => x.Quantitie != 0).ToList();
            if (WarehouseID != 0)
            {
                if (groupId != 0)
                {
                    if (itemID != 0)
                    {
                        if (attributesValueID != "0")
                        {
                            data = _context.TotalQuantitie.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Item.ItemsType).Include(t => t.ItemsStatuss).Include(t => t.Warehouse).Where(x => x.WarehouseId == WarehouseID && x.Quantitie != 0 && x.Item.GroupId == groupId && x.ItemID == itemID && x.AttributeIds == attributesValueID).ToList();
                        }
                        else
                        {
                            data = _context.TotalQuantitie.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Item.ItemsType).Include(t => t.ItemsStatuss).Include(t => t.Warehouse).Where(x => x.WarehouseId == WarehouseID && x.Quantitie != 0 && x.Item.GroupId == groupId && x.ItemID == itemID).ToList();
                        }
                    }
                    else
                    {
                        data = _context.TotalQuantitie.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Item.ItemsType).Include(t => t.ItemsStatuss).Include(t => t.Warehouse).Where(x => x.WarehouseId == WarehouseID && x.Quantitie != 0 && x.Item.GroupId == groupId).ToList();
                    }
                }
                else
                {
                    data = _context.TotalQuantitie.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Item.ItemsType).Include(t => t.ItemsStatuss).Include(t => t.Warehouse).Where(x => x.WarehouseId == WarehouseID && x.Quantitie != 0).ToList();
                }
            }
            else
            {
                if (groupId != 0)
                {
                    if (itemID != 0)
                    {
                        if (attributesValueID != "0")
                        {
                            data = _context.TotalQuantitie.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Item.ItemsType).Include(t => t.ItemsStatuss).Include(t => t.Warehouse).Where(x => x.Item.GroupId == groupId && x.Quantitie != 0 && x.ItemID == itemID && x.AttributeIds == attributesValueID).ToList();
                        }
                        else
                        {
                            data = _context.TotalQuantitie.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Item.ItemsType).Include(t => t.ItemsStatuss).Include(t => t.Warehouse).Where(x => x.Item.GroupId == groupId && x.Quantitie != 0 && x.ItemID == itemID).ToList();
                        }
                    }
                    else
                    {
                        data = _context.TotalQuantitie.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Item.ItemsType).Include(t => t.ItemsStatuss).Include(t => t.Warehouse).Where(x => x.Item.GroupId == groupId && x.Quantitie != 0).ToList();
                    }
                }
                else
                {
                    data = _context.TotalQuantitie.Include(t => t.Item.ItemsGroup).Include(t => t.Item).Include(t => t.Item.ItemsType).Include(t => t.ItemsStatuss).Include(t => t.Warehouse).Where(x => x.WarehouseId == WarehouseID && x.Quantitie != 0).ToList();
                }
            }

            foreach(var Item in data)
            {
                var CountBook = _context.Custdys.Where(x => x.WarehouseID == Item.WarehouseId && x.ItemID == Item.ItemID && x.AttributeIds == Item.AttributeIds && x.Active == true && x.ReservedForExchange == true).Count();
                var TotalItemQuantity = _context.Custdys.Where(x => x.WarehouseID == Item.WarehouseId && x.ItemID == Item.ItemID).Count();
                var TotalIssueItemQuantity = _context.Custdys.Where(x => x.WarehouseID == Item.WarehouseId && x.ItemID == Item.ItemID && !x.Active).Count();
                Item.QuantitieIsBook = CountBook;
                Item.TotalQuantity = TotalItemQuantity;
                Item.TotalIssueQuantity = TotalIssueItemQuantity;
            }
         

            return View(data);
        }

        [HttpGet]
        public IActionResult ExportTotalQuantitieItemsListAjax(long WarehouseID, long itemID, long groupId, string attributesValueID)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            var data = _context.TotalQuantitie
                .Include(t => t.Item.ItemsGroup)
                .Include(t => t.Item)
                .Include(t => t.Item.ItemsType)
                .Include(t => t.ItemsStatuss)
                .Include(t => t.Warehouse)
                .Where(x => x.Quantitie != 0)
                .ToList();

            if (WarehouseID != 0) data = data.Where(x => x.WarehouseId == WarehouseID).ToList();
            if (groupId != 0) data = data.Where(x => x.Item.GroupId == groupId).ToList();
            if (itemID != 0) data = data.Where(x => x.ItemID == itemID).ToList();
            if (!string.IsNullOrEmpty(attributesValueID) && attributesValueID != "0")
                data = data.Where(x => x.AttributeIds == attributesValueID).ToList();

            foreach (var Item in data)
            {
                var CountBook = _context.Custdys
                    .Where(x => x.WarehouseID == Item.WarehouseId
                                && x.ItemID == Item.ItemID
                                && x.AttributeIds == Item.AttributeIds
                                && x.Active
                                && x.ReservedForExchange)
                    .Count();
                Item.QuantitieIsBook = CountBook;
            }

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("TotalQuantities");

            ws.Cells[1, 1].Value = "المستودع";
            ws.Cells[1, 2].Value = "المجموعة";
            ws.Cells[1, 3].Value = "الصنف";
            ws.Cells[1, 4].Value = "النوع";
            ws.Cells[1, 5].Value = "الحالة";
            ws.Cells[1, 6].Value = "الكمية المتوفرة";
            ws.Cells[1, 7].Value = "محجوز للصرف";

            int row = 2;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.Warehouse?.WarehouseName;
                ws.Cells[row, 2].Value = item.Item?.ItemsGroup?.ItemsGroupName;
                ws.Cells[row, 3].Value = item.Item?.Name;
                ws.Cells[row, 4].Value = item.Item?.ItemsType?.Name;
                ws.Cells[row, 5].Value = item.ItemsStatuss?.Name;
                ws.Cells[row, 6].Value = item.Quantitie;
                ws.Cells[row, 7].Value = item.QuantitieIsBook;
                row++;
            }

            ws.Cells.AutoFitColumns();
            var fileBytes = package.GetAsByteArray();

            return File(fileBytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "TotalQuantities.xlsx");
        }

        public async Task<IActionResult> ActiveChange(int id, int flage,int type)
        { 

            if (id == null)
            {
                return NotFound();
            }

            var itemsAttributesValues = _context.ItemsAttributesValue.Where(a => a.ID == id).FirstOrDefault();

            if (flage == 0 && type == 1)
            {
                itemsAttributesValues.IsActive = false;
            }
            else if (flage == 1 && type == 1)
            {
                itemsAttributesValues.IsActive = true;
            }
            else if (flage == 0 && type == 2)
            {
                itemsAttributesValues.IsMandatoryChoice = false;
            }
            else if (flage == 1 && type == 2)
            {
                itemsAttributesValues.IsMandatoryChoice = true;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = 1 });
        }

        public JsonResult OpenItemDescriptions(int id)
        {
            var Data = _context.Item.Include(x => x.Mensuration).Where(a => a.ItemID == id).FirstOrDefault(); 
            return Json(Data);
        }

        public IActionResult ItemsAttributesByItemID(int id)
        { 
            var data = _context.ItemsAttributesValue.Include(x => x.Item).Include(x => x.Attribute).Include(x => x.AttributesValue).Include(x => x.AttributesValue.Attribute).Where(a => a.Item.ItemID == id).ToList();
            return View(data);
        }


        public IActionResult LinkItemsChild(int id)
        {
            var data = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(a => a.PrntID == id).ToList();
            var GroupId = _context.Item.Include(t => t.ItemsGroup).Include(t => t.ItemsType).Include(t => t.Mensuration).Where(a => a.ItemID == id).Select(a => a.GroupId).FirstOrDefault();


            ViewData["ItemID2"] = new SelectList(_context.Item.Where(a => a.PrntID != id && a.GroupId == GroupId), "ItemID", "Name");
            return View(data);
        }

        public JsonResult GetAttributesValue(int Id)
        {
            if (Id == 0)
                return Json(false);

            var ranks = _context.AttributesValue.Where(y => y.AttributeID == Id).Select(c => new
            {
                ID = c.AttributesValueID,
                Text = c.AttributeValueName
            });


            return Json(ranks);
        }

        public JsonResult AddAttributesValues(long ItemID, int AttributeID,int AttributesValueID,bool Active, bool ActiveForRequests)
        { 
            ItemsAttributesValue ItemsAttributesValues = new ItemsAttributesValue();

            var itemsAttributesValue = _context.ItemsAttributesValue.Where(a => a.AttributeValueID == AttributesValueID && a.ItemID == ItemID).Count();
            var success = "1"; 
            if (itemsAttributesValue > 0)
            {
                success = "2";
                return Json(new { success });
            }
            try
            {
                ItemsAttributesValues.ItemID = ItemID;
                ItemsAttributesValues.AttributeID = AttributeID;
                ItemsAttributesValues.AttributeValueID = AttributesValueID;
                ItemsAttributesValues.IsActive = Active;
                ItemsAttributesValues.IsMandatoryChoice = ActiveForRequests;
                ItemsAttributesValues.CreationDate = DateTime.Now;
                ItemsAttributesValues.CreatedBy = User.Identity.GetUserName();
                _context.Add(ItemsAttributesValues);
                _context.SaveChanges(); 
            }
            catch(Exception ee)
            {
                success = ee.ToString();
            }
            
            return Json(new { success });
        }

        public JsonResult DeleteChild(int id)
        {
            var itemsAttributesValue = _context.Item.Where(a => a.ItemID == id).FirstOrDefault();
            var success = "1";
            itemsAttributesValue.PrntID = 0;
            _context.SaveChanges();
            return Json(new { success });
        }

        public JsonResult AddChildItem(int ItemID, long ItemID2)
        { 
            var itemsAttributesValue = _context.Item.Where(a => a.ItemID == ItemID2).FirstOrDefault();
            var success = "1";
            itemsAttributesValue.PrntID = ItemID;
            _context.SaveChanges(); 
            return Json(new { success });
        }

        // GET: Stock/StocksItems/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            ViewData["TypeId"] = new SelectList(_context.ItemsType, "Id", "Name");
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName");
            //ViewData["STP_ST_ID"] = new SelectList(_context.STP_STVW, "STP_ST_ID", "NM_A");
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

        // GET: Stock/StocksItems/Create
        public IActionResult Create()
        { 
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName");
            ViewData["TypeId"] = new SelectList(_context.ItemsType, "Id", "Name");
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName");
            ViewData["CustdysByid"] = new SelectList(_context.CustodyOn, "ID", "Name", 1);
            //ViewData["STP_ST_ID"] = new SelectList(_context.STP_STVW.Where(a => a.HR_MJR_ST_ID == 1 && a.VSBL == true && a.PRNT_ST_ID == 1), "STP_ST_ID", "NM_A");
            return View();
        }

        // POST: Stock/StocksItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Items items)
        {
            var nvc = HttpContext.Request.Form.Files;
            if (ModelState.IsValid)
            {
                foreach (var item in nvc)
                {
                    items.ImageItems = item.FileName + DateTime.Now.ToString("MM,dd,HH,mm,ffff"); 
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Attachments\\" + items.ImageItems); 
                    using (System.IO.Stream stream = new FileStream(path, FileMode.Create))
                    {
                        item.CopyTo(stream);
                    }
                }
                items.CreationDate = DateTime.Now;
                items.CreatedBy = User.Identity.GetUserName();
                _context.Add(items);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GroupId"] = new SelectList(_context.ItemsGroup, "Id", "ItemsGroupName", items.GroupId);
            ViewData["TypeId"] = new SelectList(_context.ItemsType, "Id", "Name", items.TypeId);
            ViewData["MensurationID"] = new SelectList(_context.Mensuration, "MensurationID", "MensurationName", items.MensurationMovementID);
            ViewData["CustdysByid"] = new SelectList(_context.CustodyOn, "ID", "Name");
            //ViewData["STP_ST_ID"] = new SelectList(_context.STP_STVW, "STP_ST_ID", "NM_A", items.STP_ST_ID);
            return View(items);
        }

        // GET: Stock/StocksItems/Edit/5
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
            ViewData["CustdysByid"] = new SelectList(_context.CustodyOn, "ID", "Name", items.CustdysByid);
            //ViewData["STP_ST_ID"] = new SelectList(_context.STP_STVW, "STP_ST_ID", "NM_A", items.STP_ST_ID);

            return View(items);
        }

        // POST: Stock/StocksItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]       
        public async Task<IActionResult> Edit(long id, Items items)
        {
            if (id != items.ItemID)
            {
                return NotFound();
            }
            var nvc = HttpContext.Request.Form.Files;  
            if (ModelState.IsValid)
            {
                try
                {
                    foreach (var item in nvc)
                    {
                        items.ImageItems = item.FileName + DateTime.Now.ToString("MM,dd,HH,mm,ffff");
                        //var pathall = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Attachments\\" + item.FileName + DateTime.Now.ToString("HH:ss"));
                        //if (!System.IO.Directory.Exists(pathall))
                        //    System.IO.Directory.CreateDirectory(pathall);

                        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Attachments\\" + items.ImageItems);
                        //fileUrl = folderPath + "/" + fileName;
                        using (System.IO.Stream stream = new FileStream(path, FileMode.Create))
                        {
                            item.CopyTo(stream); 
                        } 
                    }

                    items.ModifiedBy = User.Identity.GetUserName();
                    items.ModifiedDate = DateTime.Now;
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
            ViewData["CustdysByid"] = new SelectList(_context.CustodyOn, "ID", "Name");
            //ViewData["STP_ST_ID"] = new SelectList(_context.STP_STVW, "STP_ST_ID", "NM_A", items.STP_ST_ID);
            return View(items);
        }

        // GET: Stock/StocksItems/Delete/5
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

        // POST: Stock/StocksItems/Delete/5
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

        [HttpPut]
        public IActionResult ArchiveItem(int id)
        {
            try
            {
                var item = _context.Item.FirstOrDefault(x => x.ItemID == id);

                if (item == null)
                    return Json(new { success = 0 });

                item.IsArchived = !item.IsArchived;
                _context.SaveChanges();

                return Json(new { success = 1 });
            }
            catch
            {
                return Json(new { success = 0 });
            }
        }
    }
}
