using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Main.Services.Data.Entities
{
	public class ApplicationRole : IdentityRole
	{
		[Required,StringLength(100)]
        [Display(Name = "اسم الصلاحية عربي")]
        public string TitleAr { get; set; }

		[Required, StringLength(100)]
        [Display(Name = "اسم الصلاحية أنجليزي")]
        public string TitleEn { get; set; }

		public int AppId { get; set; }

		[StringLength(400)]
		[Display(Name = "الوصف")]
		public string Details { get; set; }

		public bool IsEditable { get; set; }

        [Display(Name = "التفعيل")]
        public bool IsEnabled { get; set; }

		public bool IsEnabledExpiration { get; set; }

		[NotMapped]
		public string LocalizedName
		{
			get
			{
				if (Thread.CurrentThread.CurrentCulture.Name.Contains("en"))
					return TitleEn;
				return TitleAr;
			}

		}
	}
}
