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
	public class Permission
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public int ModuleId { get; set; }

		[Required,StringLength(50)]
		public string Name { get; set; }

		[Required, StringLength(50)]
		public string TitleAr { get; set; }

		[Required, StringLength(50)]
		public string TitleEn { get; set; }

		public int Order { get; set; }
		[Required, StringLength(400)]
		public Guid Guid { get; set; }
		[Required, StringLength(300)]
		public Guid ModuleGuid { get; set; }
		public Nullable<bool> IsEnabledExpiration { get; set; }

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
