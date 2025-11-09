using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class City
    {

        [Key]
        public int ID { get; set; }

        public int SHAMELID { get; set; }

        [Display(Name = "إسم المدينة")]
        public string NameAr { get; set; }

        [Display(Name = "إسم المدينة إنجليزي")]
        public string NameEn { get; set; }

        [ForeignKey("Regions")]
        [Display(Name = "المنطقة")]
        public int RegionID { get; set; }

        public Regions Regions { get; set; }
    }
}
