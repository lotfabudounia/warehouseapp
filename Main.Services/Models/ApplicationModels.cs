using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class ApplicationModels
    {
        public int Id { get; set; }

        [Display(Name = "اسم النظام")]
        public string Name { get; set; }

        [Display(Name = "قيمة")]
        public string Value { get; set; }

        [Display(Name = "مفتاح النظام")]
        public string Appkey { get; set; }

        [Display(Name = "تفعيل")]
        public string ActiveBy { get; set; }

        [Display(Name = "تاريخ التفعيل")]
        public DateTime ActiveAt { get; set; }

        public Guid Guid { get; set; }


        [Display(Name = "الوصف")]
        public string Descrption { get; set; }

        [Display(Name = "المنطقة")]
        public string AreaName { get; set; }

        public string UrlLink { get; set; }

		public string NameEn { get; set; }

		public string DescrptionEn { get; set; }

	}
}
