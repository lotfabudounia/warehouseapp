using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    [Table("OldCustdy_VW")]
    public class OldCustdy
    {
        [Key]
        public int SC_CSTDY_ID { get; set; }
        public string NationalID { get; set; }
        public string FullName { get; set; }
        public string LevelName { get; set; }
        public string Workstate { get; set; }
        public string MJR_ST_Name { get; set; }
        public string DepartmentName { get; set; }
        public string ItemName { get; set; }
        public string GroupName { get; set; }
        public string? No { get; set; }
        public string? SER_NO { get; set; }
    }
}
