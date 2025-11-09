using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stocks.Services.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prisons.KPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Policy = "Admin")]
 
    public class ItemsLookupsController : ControllerBase
    {
        private readonly StocksDbContext _context;

        public ItemsLookupsController(StocksDbContext context)
        {
            _context = context;
        }

        //[HttpGet]
        //public async Task<ActionResult> GetQualityStandard()
        //{
        //    //SettingLookups response = new SettingLookups();
        //    //response.ItemsGroup = await _context.ItemsGroup.
        //    //          OrderBy(x => x.Name)?.Select(x => new { x.Id, x.Name }).ToListAsync();

        //    response.ItemsType = await _context.ItemsType.
        //              OrderBy(x => x.Name)?.Select(x => new { x.Id, x.Name }).ToListAsync();
        //    return Ok(response);
        //}
    }
    //public class SettingLookups
    //{
    //    public object ItemsGroup { get; set; }
    //    public object ItemsType { get; set; }

    //}
}
