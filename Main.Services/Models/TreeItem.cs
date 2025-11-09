using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Main.Services.Models
{
	public class TreeItem
	{
		public string id { get; set; }
		public string text { get; set; }
		public List<TreeItem> nodes { get; set; }
	}
}
