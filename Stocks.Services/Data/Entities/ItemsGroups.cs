using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
	//مجموعات الأصناف
	public class ItemsGroups
	{
		[Key]
		public int Id { get; set; }

		[Required]
		[Display(Name = "الرمز")]
		public string Code { get; set; }

		[StringLength(50)]
		[Required]
		[Display(Name = "إسم المجموعة")]
		public string ItemsGroupName { get; set; }  

		[Display(Name = "الوصف")]
		public string Description { get; set; } 

		[Required]
		[ForeignKey("GroupCategory")]
		[Display(Name = "فئة المجموعة")]
		public int GroupCategoryId { get; set; }

		[Display(Name = "مجموعة رئيسية")]
		public bool TypeGroup { get; set; }

		[Display(Name = "ملاحظات")]
		public string Note { get; set; }

		[Display(Name = "فعال")]
		public bool IsActive { get; set; }

		[Display(Name = "آليات")]
		public bool Mechanisms { get; set; }

		[Display(Name = "قطع غيار")]
		public bool SpareParts { get; set; }

		[NotMapped] 
		public Boolean FalgSHAMEL { get; set; }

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




		public GroupCategorys GroupCategory { get; set; }

        // الربط بالإدارة
        [Required]
        [ForeignKey("SupplyDepartment")]
        [Display(Name = "الإدارةالمسؤولة")]
        public int SupplyDepartmentID { get; set; } = 1;

        public SupplyDepartments SupplyDepartment { get; set; } // Navigation property


    }
}
