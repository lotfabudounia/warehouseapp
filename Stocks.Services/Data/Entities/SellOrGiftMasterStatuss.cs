using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class SellOrGiftMasterStatuss
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "الحالة")]
        public string StatusName { get; set; }
    }
}
