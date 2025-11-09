using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
	public class ItemsTypes
	{
		[Key]
		public int Id { get; set; }

		[StringLength(50)]
		public string Name { get; set; }

		[StringLength(50)]
		public string NameEn { get; set; }

		public int Order { get; set; }
	}
}
