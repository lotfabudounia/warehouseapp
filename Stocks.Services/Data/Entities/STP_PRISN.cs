using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    [Table("STP_PRISN_VW")]
    public class STP_PRISN
    {
        [Key]
        public int STP_PRISN_ID { get; set; }
        public int PRNT_PRISN_ID { get; set; }
        public string CD { get; set; }
        public string NM_A { get; set; }
        public string NM_L { get; set; }
        public string DESC_A { get; set; }
        public string DESC_L { get; set; }
        public string LVL { get; set; }
        public int SEC_UNT_ID { get; set; }
        public int PRISN_TP { get; set; }
        public bool active { get; set; } 

    }
}
