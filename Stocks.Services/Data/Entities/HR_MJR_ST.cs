using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    [Table("HR_MJR_ST_VW")]
    public class HR_MJR_ST
    { 
        [Key]
        public int STP_ST_ID { get; set; }
        public int HR_MJR_ST_ID { get; set; }
        public string Sec_unt_Nm { get; set; } 
        public int Sec_unt_Ext_Nm { get; set; }
        public bool IsVisible { get; set; } 
    }
}
