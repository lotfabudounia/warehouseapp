using Dapper;
using Stocks.Services.Commn;
using Stocks.Services.IServices;
using Stocks.Services.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Services
{

    public class StockService: IStockService
    {
        List<InventoryView> _InventoryViewsModels = new List<InventoryView>();
        public List<InventoryView> GetInventoryView(long Id,int InventoryTypeId)
        {
            _InventoryViewsModels = new List<InventoryView>();
            using (IDbConnection con = new SqlConnection(Global.ConnectionString))
            {

                if (con.State == ConnectionState.Closed) con.Open();
                var oRequestView = con.Query<InventoryView>("SELECT * from InventoryView where MovementId = '"+ Id + "' and InventoryTypeId = '" + InventoryTypeId + "'").ToList();
                if (oRequestView != null && oRequestView.Count() > 0)
                {
                    _InventoryViewsModels = oRequestView;
                }
            }
            return _InventoryViewsModels;
        }

        //public List<PiechartOption> GetChartDataRequestCountByServiceProvider(string userName)
        //{
        //    var Options = new List<PiechartOption>();

        //    using (IDbConnection con = new SqlConnection(Global.ConnectionString))
        //    {
        //        if (con.State == ConnectionState.Closed) con.Open();
        //        DynamicParameters parameters = new DynamicParameters();
        //        parameters.Add("@userName", userName);
        //        var oSettings = con.Query<PiechartOption>("dashboard.PieChartDataRequestCountByServiceProvider", parameters, commandType: CommandType.StoredProcedure).ToList();
        //        if (oSettings != null && oSettings.Count() > 0)
        //        {
        //            Options = oSettings;
        //        }
        //    }
        //    return Options;
        //}

        public List<DashbordWarehose> GetChartDataRequestCountByServiceProvider(int HR_MJR_ST_ID)
        {
            var Options = new List<DashbordWarehose>();

            using (IDbConnection con = new SqlConnection(Global.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open(); 
                var oSettings = con.Query<DashbordWarehose>("SELECT * from DashbordWarehoseByMJR_ST where HR_MJR_ST_ID = " + HR_MJR_ST_ID).ToList();
                if (oSettings != null && oSettings.Count() > 0)
                {
                    Options = oSettings;
                }
            }
            return Options;
        }

        public List<ColumnChartOption> GetColumnChartDataItemsCountByQuantityStatus(int regionId)
        {
            var Options = new List<ColumnChartOption>();

            using (IDbConnection con = new SqlConnection(Global.ConnectionString))
            {
                if (con.State == ConnectionState.Closed) con.Open();
                DynamicParameters parameters = new DynamicParameters();
              
                parameters.Add("@RegionId", regionId);
                var oSettings = con.Query<ColumnChartOption>("GetColumnChartDataItemsCountByQuantityStatus", parameters, commandType: CommandType.StoredProcedure).ToList();
                if (oSettings != null && oSettings.Count() > 0)
                {
                    Options = oSettings;
                }
            }
            return Options;
        }
    }
}
