using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Main.Services.Models
{
	public class SubscriptionDetails
	{

		[Display(Name = "StartDate")]
		[JsonPropertyName("sd")]
		public Nullable<DateTime> StartDate { get; set; }


		[Display(Name = "ExpireDate")]
		[JsonPropertyName("ed")]
		public Nullable<DateTime> ExpireDate { get; set; }


		[Display(Name = "TopicsCount")]
		[JsonPropertyName("tc")]
		public Nullable<int> TopicsCount { get; set; }

		[Display(Name = "ArchivingTopicsCount")]
		[JsonPropertyName("atc")]
		public Nullable<int> ArchivingTopicsCount { get; set; }




		[StringLength(50, ErrorMessage = "InvalidData")]
		[Display(Name = "ServerId")]
		[JsonPropertyName("si")]
		public string ServerId { get; set; }

		[Display(Name = "CreatedDate")]
		[JsonPropertyName("cd")]
		public DateTime CreatedDate { get; set; }


		[Display(Name = "UpdatedDate")]
		[JsonPropertyName("ud")]
		public DateTime UpdatedDate { get; set; }


		[Display(Name = "SuspendedPermissions")]
		[JsonPropertyName("sp")]
		public List<string> SuspendedPermissions { get; set; }


	}
}
