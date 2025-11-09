using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Data.Entities
{
	public class RolePermission
	{
		[Key]
		public int Id { get; set; }

		[Required,StringLength(450)]
		[ForeignKey("Role")]
		public string RoleId { get; set; }

		[Required]
		[ForeignKey("Permission")]
		public int PermissionId { get; set; }


		public ApplicationRole Role { get; set; }
		public Permission Permission { get; set; }
	}
}
