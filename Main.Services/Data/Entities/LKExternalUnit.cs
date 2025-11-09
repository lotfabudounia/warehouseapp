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
	public class LKExternalUnit
	{
		[Key]
		public int Id { get; set; }

		[StringLength(50)]
		public string Name { get; set; }

		[StringLength(50)]
		public string NameEn { get; set; }

		public int Order { get; set; }

		[NotMapped]
		public string LocalizedName
		{
			get
			{
				if (Thread.CurrentThread.CurrentCulture.Name.Contains("en"))
					return NameEn;
				return Name;
			}

		}
	}
}
