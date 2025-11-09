using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
	//نوع الجرد
	public class InventoryType
	{
		[Key]
		public int Id { get; set; }

		[StringLength(50)]
		[Display(Name = "الإسم")]
		public string InventoryTypeName { get; set; } 
	}
}
