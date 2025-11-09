using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
	public class Regions
	{
		[Key]
		public int Id { get; set; }

		public int SHAMELId { get; set; }

		[StringLength(50)]
		[Required]
		[Display(Name = "إسم الجهة")]
		public string Name { get; set; }

		public int MJR_ST_Code { get; set; }
	} 
}
