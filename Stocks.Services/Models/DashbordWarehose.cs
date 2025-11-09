using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Models
{
    public class DashbordWarehose
    {
        public int series { get; set; }
        public string labels { get; set; }
        public string colors { get; set; }
    }

    public class ColumnChartOption
    {

        public string seriesName { get; set; }
        public int seriesData { get; set; }

        public string Colorcode { get; set; }
        public string xaxiscategories { get; set; }

        public int ItemID { get; set; }
        public int QuantityStatus { get; set; }
    }
}
