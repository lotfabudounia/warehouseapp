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
	public class Application
	{
		[Key]
		public int Id { get; set; }

		[Required,StringLength(50)]
		public string Name { get; set; }

		[Required, StringLength(50)]
		public string Value { get; set; }

		[Required, StringLength(320)]
		public string Appkey { get; set; }

		[Required, StringLength(450)]
		public string ActiveBy { get; set; }

		public DateTime ActiveAt { get; set; }

		[Required, StringLength(350)]
		public string Descrption { get; set; }

		[Required, StringLength(300)]
		public Guid Guid { get; set; }

		[Required, StringLength(50)]
		public string AreaName { get; set; }

		[Required, StringLength(250)]
		public string UrlLink { get; set; }

		[Required, StringLength(50)]
		public string NameEn { get; set; }

		[Required, StringLength(350)]
		public string DescrptionEn { get; set; }	
	
		public bool IsSystem { get; set; }
		public int Order { get; set; }

		[Required, StringLength(150)]
		public string Icon { get; set; }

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
