using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Main.Services.Data.Entities
{
	public class MenuItem
	{
		[Key]
		public int Id { get; set; }

		[Display(Name = "تابع لـ")]
		public int ParentId { get; set; }

		[StringLength(50)]
		[Display(Name = "الإسم بالعربية")]
		public string NameAr { get; set; }

		[StringLength(50)]
		[Display(Name = "الإسم بالإنجليزية")]
		public string NameEn { get; set; }

		[StringLength(50)]
		[Display(Name = "الأيقونه")]
		public string Icon { get; set; }

		[StringLength(100)]
		public string Link { get; set; }

		[StringLength(100)]
		public string Areas { get; set; }

		public Nullable<int> Order { get; set; }

		public Nullable<bool> IsActive { get; set; }

	}
}
