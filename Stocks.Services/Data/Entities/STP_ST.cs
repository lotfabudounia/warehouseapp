using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Stocks.Services.Data.Entities
{
    [Table("STP_ST_VW")]
    public class STP_ST
    { 
        [Key]
        public int STP_ST_ID { get; set; }   
        public int? PRNT_ST_ID { get; set; }
        public int? STP_PRISN_ID { get; set; }
        public string CD { get; set; }
        public string TYP { get; set; }
        public string NM_A { get; set; }
        public string DESC_A { get; set; }
        public string LVL { get; set; }
        public int HR_MJR_ST_ID { get; set; }
        public Boolean VSBL { get; set; }
        public int? managerId { get; set; }
    }
}
