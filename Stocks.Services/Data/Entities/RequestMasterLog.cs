using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class RequestMasterLog
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "الطلب")]
        public int RequestID { get; set; }

        [Required]
        [Display(Name = "المستخدم")]
        public string NationalID { get; set; }

        [Required]
        [Display(Name = "من حالة الطلب")]
        public int StatusIDOld { get; set; }

        [Required]
        [Display(Name = "إلى حالة الطلب")]
        public int StatusID { get; set; }

        [Display(Name = "CreationDate")]
        public DateTime CreationDate { get; set; } 
         
    }
}
