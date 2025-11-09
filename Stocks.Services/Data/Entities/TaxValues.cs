using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class TaxValues
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "نسبة الضريبة")]
        public int TaxValue { get; set; }

        [Required]
        [Display(Name = "حالة الضريبة")]
        public Boolean Avtive { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }

    }
}
