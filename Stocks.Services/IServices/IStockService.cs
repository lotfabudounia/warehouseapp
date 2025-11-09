using Stocks.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.IServices
{
   public interface IStockService
    {
        List<InventoryView> GetInventoryView(long Id,int InventoryTypeId);
        List<DashbordWarehose> GetChartDataRequestCountByServiceProvider(int HR_MJR_ST_ID);
        List<ColumnChartOption> GetColumnChartDataItemsCountByQuantityStatus(int regionId);
    }
}
