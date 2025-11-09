using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{

	//نوع الصنف
	//مستديم - مستهلك
	public class ItemsTypes
	{
		[Key]
		public int  Id { get; set; }

		[StringLength(50)]
		[Required]
		[Display(Name = "الإسم")]
		public string Name { get; set; }

		[StringLength(50)]
		public string NameEn { get; set; }

		public int Order { get; set; }
	}
}
