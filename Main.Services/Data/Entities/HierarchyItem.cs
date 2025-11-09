using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Main.Services.Data.Entities
{
	public class HierarchyItem
	{
		[Key]
		public int Id { get; set; }

		[Display(Name = "Parent")]
		//[ForeignKey("Parent")]
		public int? ParantId { get; set; }

		[Display(Name = "Type")]
		public int TypeId { get; set; }

		[StringLength(200)]
		[Display(Name = "Name")]
		public string Name { get; set; }

		[StringLength(200)]
		[Display(Name = "Name")]
		public string NameEn { get; set; }

		[Display(Name = "Active?")]
		public bool IsActive { get; set; }

		[StringLength(200)]
		[Display(Name = "Name")]
		public int RegionId { get; set; }

		[Display(Name = "CreationDate")]
		public DateTime CreationDate { get; set; }

		[StringLength(50)]
		[Display(Name = "CreatedBy")]
		public string CreatedBy { get; set; }

		[Display(Name = "ModifiedDate")]
		public DateTime ModifiedDate { get; set; }

		[StringLength(50)]
		[Display(Name = "ModifiedBy")]
		public string ModifiedBy { get; set; }

		public bool IsUserInArchiving { get; set; }
		public Nullable<int> FormId { get; set; }
		public string ItemCode { get; set; }
		public string itemNumber { get; set; }

		public bool DeletedByAdmin { get; set; }

		[DataType(DataType.MultilineText)]
		public string DeleteNotes { get; set; }
		//public HierarchyItem Parent { get; set; }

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
