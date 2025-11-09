using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
	//فئات المستودع
	public class GroupCategorys
	{
		[Key]
		public int GroupCategoryId { get; set; }

		[StringLength(50)]
		[Required]
		[Display(Name = "الإسم")]
		public string GroupCategoryName { get; set; } 
	}
}
